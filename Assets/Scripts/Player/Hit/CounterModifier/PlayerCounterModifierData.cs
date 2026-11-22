using UnityEngine;
[CreateAssetMenu(
    fileName = "PlayerCounterModifierData",
    menuName = "WhiteWitch/Player/Counter Modifier Data")]
public class PlayerCounterModifierData : ScriptableObject
{
    [field: SerializeField, Min(1f)]
    public float DamageMultiplier {get; private set;}

    [field: SerializeField, Min(1f)]
    public float ImpactMultiplier {get; private set;}

    [field: SerializeField, Min(0f)]
    public float ImpactResistanceMultiplier {get; private set;}

    [field: SerializeField, Min(1f)]
    public float KnockbackMultiplier {get; private set;}

    [field: SerializeField, Min(1f)]
    public float StaggerDurationMultiplier {get; private set;}


}