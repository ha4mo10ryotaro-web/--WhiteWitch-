using UnityEngine;

public sealed class PlayerDamageReceiver :
    MonoBehaviour,
    IPlayerDamageReceiver
{
    private PlayerStatusModule status;
    private PlayerHitResolver hitResolver;
    private PlayerReactionModule reaction;
    private PlayerController controller;

    private void Awake()
    {
        status =
            GetComponent<PlayerStatusModule>();

        hitResolver =
            GetComponent<PlayerHitResolver>();

        reaction =
            GetComponent<PlayerReactionModule>();

        controller = 
            GetComponent<PlayerController>();
    }

    public void ReceiveHit(
        PlayerHitData hitData)
    {
        if (status.Health.IsDead)
        {
            return;
        }

        //無敵状態問い合わせ
        if(controller.DisablesHit)
        {
            //無敵時のエフェクトなど
            return;
        }

        //パリィ成立判定


        PlayerHitResult result =
            hitResolver.Resolve(hitData);

        Debug.Log(
            $"PlayerHitResult: " +
            $"Damage={result.AppliedDamage}, " +
            $"Counter={result.CounterType}, " +
            $"Stagger={result.StaggerResult}, " +
            $"StaggerTime={result.StaggerDuration}, " +
            $"Knockback={result.AppliedKnockback}",
            this);

        status.Health.TakeDamage( result.AppliedDamage);

        if (status.Health.IsDead)
        {
            return;
        }

        if (result.ShouldStagger)
        {
            reaction.Stagger.RequestStagger(result.StaggerDuration);
        }

        if (result.ShouldKnockback)
        {
            //怯む時は怯み時間をノックバック時間の上限にする
            float knockbackDurationLimit =
                result.ShouldStagger ?
                result.StaggerDuration :
                0f;

            reaction.Knockback.RequestKnockback( 
                result.KnockbackDirection, 
                result.AppliedKnockback,
                knockbackDurationLimit);
        }
    }
}
