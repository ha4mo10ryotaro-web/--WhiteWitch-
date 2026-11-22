using UnityEngine;
[CreateAssetMenu(
    fileName = "PlayerCounterModifierSet",
    menuName = "WhiteWitch/Player/Counter Modifier Set")]
public class PlayerCounterModifierSettings : ScriptableObject
{
    [field: SerializeField]
    public PlayerCounterModifierData Normal {get; private set;}

    [field: SerializeField]
    public PlayerCounterModifierData Counter {get; private set;}

    [field: SerializeField]
    public PlayerCounterModifierData PunishCounter {get; private set;}

    public PlayerCounterModifierData Get(
        CounterType counterType)
    {
        switch (counterType)
        {
            case CounterType.Counter:
                return Counter;

            case CounterType.PunishCounter:
                return PunishCounter;

            default:
                return Normal;
        }
    }
}
