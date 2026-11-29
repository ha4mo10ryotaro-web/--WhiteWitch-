using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyParryReceiver :
    MonoBehaviour,
    IEnemyParryReceiver
{
    private EnemyHitResolver resolver;
    private EnemyReactionModule reaction;

    private void Awake()
    {
        resolver = GetComponent<EnemyHitResolver>();
        reaction = GetComponent<EnemyReactionModule>();
    }

    public void ReceiveParry(
        PlayerParryResult parryResult)
    {
        Debug.Log(
            $"EnemyがParry結果を受信 | " +
            $"Type={parryResult.ParryType} | " +
            $"Resolution={parryResult.ResolutionBuildUp} | " +
            $"Impact={parryResult.ParryImpact}",
            this
        );

        //Player側のParryデータを自身が扱う値・形に変換
        EnemyParryReactionResult reactionResult =
            resolver.ResolveParryReaction(parryResult);

        ApplyParryReaction(reactionResult);

        ApplyResolution(parryResult.ResolutionBuildUp);
    }

//Reactionモジュール辺りへの応答
    private void ApplyParryReaction(
        EnemyParryReactionResult result)
    {
        if ((result.StaggerResult != StaggerResult.None)
            || (result.StaggerResult != StaggerResult.Failed))
        {
            reaction.Stagger.RequestStagger
                (result.StaggerDuration);
        }

        if (result.KnockbackDistance > 0f)
        {
            reaction.Knockback.RequestKnockback(
                result.KnockbackDirection,
                result.KnockbackDistance
            );
        }

        Debug.Log(
            $"Enemy Parry Reaction適用 | " +
            $"Stagger={result.StaggerResult} | " +
            $"Duration={result.StaggerDuration:F3} | " +
            $"Knockback={result.KnockbackDistance:F3}",
            this
        );
    }

    //解像度蓄積
    private void ApplyResolution(
        float resolutionBuildUp)
    {
        if (resolutionBuildUp <= 0f)
        {
            return;
        }

        Debug.Log(
            $"EnemyへResolution蓄積要求 | " +
            $"Amount={resolutionBuildUp}",
            this
        );
    }
}
