using UnityEngine;
[RequireComponent(typeof(PlayerStatsData))]
[RequireComponent(typeof(PlayerDynamicStats))]
[RequireComponent(typeof(PlayerHealth))]
[DisallowMultipleComponent]
public class PlayerStatusModule : MonoBehaviour
{
    [field: SerializeField]
    public PlayerStatsData Stats{get; private set;}

    public PlayerDynamicStats DynamicStats {get; private set;}

    public PlayerHealth Health {get; private set;}

    private void Awake()
    {
        if(Stats == null)
        {
            Debug.LogError($"PlayerStatsDataがありません");
            
            enabled = false;
            return;
        }

        DynamicStats = GetComponent<PlayerDynamicStats>();
        Health = GetComponent<PlayerHealth>();

        DynamicStats.Initialize(this);
        Health.Initialze(this);
    }

}
