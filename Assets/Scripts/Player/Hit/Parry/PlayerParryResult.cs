using UnityEngine;
public readonly struct PlayerParryData
{
    public float InkRecovery{ get; }

    public float ResolutionBuildUp {get; }

    public float ParryImpact{ get;}

    public float JustInkMultiplier{get;}

    public float JustResolutionMultiplier { get; }

    public float JustImpactMultiplier { get;}

    public float JustCorruptionRecovery { get; }

    public PlayerParryData(
        float inkRecovery,
        float resolutionBuildUp,
        float parryImpact,
        float justInkMultiplier,
        float justResolutionMultiplier,
        float justImpactMultiplier,
        float justCorruptionRecovery)
    {
        InkRecovery =
            Mathf.Max(0f, inkRecovery);

        ResolutionBuildUp =
            Mathf.Max(0f, resolutionBuildUp);

        ParryImpact =
            Mathf.Max(0f, parryImpact);

        JustInkMultiplier =
            Mathf.Max(0f, justInkMultiplier);

        JustResolutionMultiplier =
            Mathf.Max(0f, justResolutionMultiplier);

        JustImpactMultiplier =
            Mathf.Max(0f, justImpactMultiplier);

        JustCorruptionRecovery =
            Mathf.Max(0f, justCorruptionRecovery);
    }
}


public readonly struct PlayerParryResult
{
    public PlayerParryType ParryType{get; }

    public Vector3 ParryDirection { get; }
    public float InkRecovery { get; }
    public float ResolutionBuildUp { get; }
    public float CorruptionRecovery{ get; } 
    public float ParryImpact { get; }

    public PlayerParryResult(
        PlayerParryType parryType,
        Vector3 parryDirection,
        float inkRecovery,
        float resolutionBuildUp,
        float corruptionRecovery,
        float parryImpact)
    {
        ParryType = parryType;
        ParryDirection = parryDirection;
        InkRecovery = inkRecovery;
        ResolutionBuildUp = resolutionBuildUp;
        CorruptionRecovery = corruptionRecovery;
        ParryImpact = parryImpact;
    }
}