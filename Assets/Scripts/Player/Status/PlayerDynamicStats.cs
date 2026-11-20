using UnityEngine;

public class PlayerDynamicStats : MonoBehaviour
{
    private PlayerStatusModule status;
    private bool isInitialized;
    
    public float BaseDefence => status.Stats.Defence;
    public float BaseImpactResistance => status.Stats.ImpactResistance;


    public float CurrentDefence {get; private set;}
    public float CurrentImpactResistance {get; private set;}

    public void Initialize(PlayerStatusModule statusModule)
    {
        if(isInitialized)
        {
        return;
        }

        status = statusModule;
        CurrentDefence = BaseDefence;
        CurrentImpactResistance = BaseImpactResistance;

        isInitialized = true;
    }
}
