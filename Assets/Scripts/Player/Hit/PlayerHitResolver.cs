using UnityEngine;

public sealed class PlayerHitResolver :
    MonoBehaviour
{
    [SerializeField]
    private PlayerCounterModifierSettings modifierSettings;
    [SerializeField]
    private float heavyStaggerBorderline = 1.5f;
    [SerializeField]
    private float heavyStaggerMultiplier = 1.2f;

    private PlayerController player;
    private PlayerCombat combat;
    private PlayerStatusModule status;
    private PlayerStateMachine stateMachine;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        
        combat = GetComponent<PlayerCombat>();

        status = GetComponent<PlayerStatusModule>();

        stateMachine = GetComponent<PlayerStateMachine>();
    }

    public PlayerHitResult Resolve(
        PlayerHitData hitData)
    {
        CounterType counterType =
            ResolveCounterType();

        PlayerCounterModifierData modifier =
            modifierSettings.Get(counterType);

        float damage =
            ResolveDamage(hitData.Damage, modifier);

        StaggerResult staggerResult =
            ResolveStagger(hitData.Impact, modifier);

        float staggerDuration =
            ResolveStaggerDuration(staggerResult, modifier);

        float knockback =
            ResolveKnockback(hitData.Knockback, staggerResult, modifier);

        return new PlayerHitResult(
            damage,
            knockback,
            hitData.Direction,
            staggerDuration,
            counterType,
            staggerResult);
    }

    private CounterType ResolveCounterType()
    {
        if (stateMachine.CurrentStateType
            != typeof(PlayerAttackState))
        {
            return CounterType.None;
        }

        switch (combat.CurrentPhase)
        {
            case AttackPhase.Startup:
                return CounterType.Counter;

            case AttackPhase.Recovery:
                return CounterType.PunishCounter;

            //case AttackPhase.Active:
              //  return (相打ち判定)

            default:
                return CounterType.None;
        }
    }

     private float ResolveDamage(float damage, PlayerCounterModifierData modifier)
    {
        //ここから更に防御力補正が乗る
        float appliedDamage = damage * modifier.DamageMultiplier;

        float DefenceRate = ResolveDefence();
        return Mathf.Max(0f, appliedDamage * DefenceRate);
    }

    private float ResolveDefence()
    {
        return status.Stats.Defence * 2f / (status.Stats.Defence + status.DynamicStats.CurrentDefence);
    }

    //怯み判定。攻撃側の衝撃値とこちら側の衝撃値にお互いに補正を掛けた後に判定を行う
    private StaggerResult ResolveStagger(float incomingImpact, PlayerCounterModifierData counterModifier)
    {
        //スーパーアーマー状態なら怯まない
        if(player.HasSuperArmor)
        {
            return StaggerResult.Failed;
        }

        float effectiveImpact =
            incomingImpact * counterModifier.ImpactMultiplier;

        float effectiveResistance =
            ResolveImpactResistance(
                status.DynamicStats.CurrentImpactResistance,
                counterModifier.ImpactResistanceMultiplier);

        if(effectiveResistance <= 0f)
        {
            return StaggerResult.Guaranteed;
        }
        
        if(effectiveImpact <= 0f)
        {
            return StaggerResult.Failed;
        }

        float impactRate = effectiveImpact / effectiveResistance;
        if(impactRate >= heavyStaggerBorderline)
        {
            return StaggerResult.Heavy;
        }

        double successRate = ( Mathf.Pow((effectiveImpact / effectiveResistance), 3) - 0.1) / 0.9;

        if(successRate <= 0)
        {
            return StaggerResult.Failed;
        }

        if(successRate >= 1)
        {
            return StaggerResult.Guaranteed;
        }
        else if(successRate > Random.value)
        {
            return StaggerResult.ChanceSuccess;
        }
        else
        {
            return StaggerResult.Failed;
        }
    }

    private float ResolveImpactResistance(float resistance, float multiplyer)
    {
        //耐衝撃値側の補正はcurrentStats側で
        return resistance * multiplyer;
    }

    private float ResolveKnockback (float knockback, StaggerResult staggerResult, PlayerCounterModifierData modifier)
    {
        //スーパーアーマー状態ならノックバックしない
        if(player.HasSuperArmor)
        {
            return 0f;
        }

        float Weight = Mathf.Max(0.01f, status.Stats.Weight);
        float appliedknockback =
            knockback / Weight * modifier.KnockbackMultiplier;

        if (staggerResult == StaggerResult.Heavy)
        {
            appliedknockback *= heavyStaggerMultiplier;
        }

        return  Mathf.Max(0f, appliedknockback);
    }

    private float ResolveStaggerDuration(StaggerResult staggerResult, PlayerCounterModifierData modifier)
    {
        if (staggerResult == StaggerResult.None ||
            staggerResult == StaggerResult.Failed)
        {
            return 0f;
        }

        float duration = status.Stats.BaseStaggerDuration * modifier.StaggerDurationMultiplier;

        if (staggerResult == StaggerResult.Heavy)
        {
            duration *= heavyStaggerMultiplier;
        }
        return Mathf.Max(0f, duration);
    }
}
