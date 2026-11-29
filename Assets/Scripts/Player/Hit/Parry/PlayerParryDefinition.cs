using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerParryDefinition",
    menuName = "WhiteWitch/Player/Parry Definition")]
public sealed class PlayerParryDefinition :
    ScriptableObject
{
    [Header("通常Parry報酬")]
    [SerializeField, Min(0f)]
    private float inkRecovery = 10f;

    [SerializeField, Min(0f)]
    private float resolutionBuildUp = 20f;

    [SerializeField, Min(0f)]
    private float parryImpact = 20f;

    [Header("Just Parry補正")]
    [SerializeField, Min(0f)]
    private float justInkMultiplier = 2f;

    [SerializeField, Min(0f)]
    private float justResolutionMultiplier = 2f;

    [SerializeField, Min(0f)]
    private float justImpactMultiplier = 2f;

    [SerializeField, Min(0f)]
    private float justCorruptionRecovery = 5f;

    public float InkRecovery =>
        inkRecovery;

    public float ResolutionBuildUp =>
        resolutionBuildUp;

    public float ParryImpact =>
        parryImpact;

    public float JustInkMultiplier =>
        justInkMultiplier;

    public float JustResolutionMultiplier =>
        justResolutionMultiplier;

    public float JustImpactMultiplier =>
        justImpactMultiplier;

    public float JustCorruptionRecovery =>
        justCorruptionRecovery;
}