using UnityEngine;

public readonly struct PlayerHitResult
{
    public float AppliedDamage { get; }
    public float AppliedKnockback { get; }
    public Vector3 KnockbackDirection { get; }

    public float StaggerDuration { get; }

    public CounterType CounterType { get; }
    public StaggerResult StaggerResult { get; }

    public bool ShouldStagger =>
        StaggerResult == StaggerResult.ChanceSuccess ||
        StaggerResult == StaggerResult.Guaranteed ||
        StaggerResult == StaggerResult.Heavy;

    public bool ShouldKnockback =>
        AppliedKnockback > 0f;

    public PlayerHitResult(
        float appliedDamage,
        float appliedKnockback,
        Vector3 knockbackDirection,
        float staggerDuration,
        CounterType counterType,
        StaggerResult staggerResult)
    {
        AppliedDamage =
            Mathf.Max(0f, appliedDamage);

        AppliedKnockback =
            Mathf.Max(0f, appliedKnockback);

        KnockbackDirection =
            knockbackDirection;

        StaggerDuration =
            Mathf.Max(0f, staggerDuration);

        CounterType =
            counterType;

        StaggerResult =
            staggerResult;
    }

}

