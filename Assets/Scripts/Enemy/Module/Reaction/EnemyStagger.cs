using UnityEngine;

public class EnemyStagger : MonoBehaviour
{
    public bool IsStaggered { get; private set; }
    //protection更新処理を動かす？
    private bool HasStaggerProtection => protectionTimer > 0f;

    //現在、耐衝撃値に自身が補正をかけている倍率の合計値  
    private float multiplier => status.Stats.PostImpactResistanceMultiplier;      
    private float totalMultiplier;
    private float staggerTimer;
    private float protectionTimer;
    //相手の攻撃種類や自身の状態によって耐衝撃値補正秒数が変化するならDamageResolverで計算してからRequestStaggerの引数で渡す
    private float protectionDuration => status.Stats.PostStaggerProtectionDuration;

    private EnemyMovement movement;
    private EnemyCombat combat;
    private EnemyStatusModule status;
    private EnemyStateMachine stateMachine;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<EnemyCombat>();
        status = GetComponent<EnemyStatusModule>();
        stateMachine = GetComponent<EnemyStateMachine>();

        IsStaggered = false;
        totalMultiplier = 0f;
        staggerTimer = 0f;
        protectionTimer = 0f;
    }

    public bool RequestStagger(float duration)
    {
        if(duration <= 0f)
        {
            return false;
        }

        if (status.Health.IsDead)
        {
            return false;
        }


        //スーパーアーマー判定はここに。

        movement.Stop();
        combat.CancelAttack();

        //AttackState途中再開防止措置
        if (stateMachine.CurrentStateType == typeof(EnemyAttackState))
        {
            stateMachine.SwitchState<EnemyChaseState>();
        }


        BeginStagger(duration,
            protectionDuration);

        return true;
    }

    public void BeginStagger(float duration, float protectionDuration)
    {
        Debug.Log($"{name}:怯み開始。{duration}秒");

        IsStaggered = true;

        //残り時間と受けた怯み時間の長い方を優先、延長はさせない
        staggerTimer = Mathf.Max(staggerTimer, duration);

        //怯み時間+保護保証時間=総合保証時間
        float totalProtectionDuration = 
            duration + Mathf.Max(0f, protectionDuration);

        //怯み時間同様に残り時間と比較
        protectionTimer =
            Mathf.Max(protectionTimer, totalProtectionDuration);

        status.DynamicStats.ChangeImpactResistance
            (multiplierValue : multiplier);

        totalMultiplier += multiplier;
    }

    private void Update()
    {
        UpdateStagger();
        UpdateProtection();
    }

    private void UpdateStagger()
    {
        if(!IsStaggered)
        {
            return;
        }

        staggerTimer -= Time.deltaTime;

        if(staggerTimer <= 0f)
        {
            EndStagger();
        }

    }
        private void EndStagger()
    {
        IsStaggered = false;
        staggerTimer = 0f;
    }

    private void UpdateProtection()
    {
        if(!HasStaggerProtection)
        {
            return;
        }

        protectionTimer -= Time.deltaTime;

        if(protectionTimer > 0f)
        {
            return;
        }

        EndStaggerProtection();
    }

    private void EndStaggerProtection()
    {
        protectionTimer = 0f;

        status.DynamicStats.ChangeImpactResistance
            (multiplierValue : -totalMultiplier);
        totalMultiplier = 0f;
    }

    public void CancelAll()
    {
        IsStaggered = false;
        staggerTimer = 0f;

        protectionTimer = 0f;

        status.DynamicStats.ChangeImpactResistance
            (multiplierValue : -totalMultiplier);
        totalMultiplier = 0f;
    }
}
