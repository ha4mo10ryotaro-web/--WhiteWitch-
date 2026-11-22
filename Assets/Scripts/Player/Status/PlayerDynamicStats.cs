using UnityEngine;

public class PlayerDynamicStats : MonoBehaviour
{
    private PlayerStatusModule status;
    private bool isInitialized;
    
    public float BaseDefence => status.Stats.Defence;
    public float CurrentDefence {get; private set;}




    public float BaseImpactResistance => status.Stats.ImpactResistance;
    public float CurrentImpactResistance {get; private set;}
    private float impactResistanceAdditive;
    private float impactResistanceMultiplier;


    //StatusModuleから初期化を行う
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


    public void ChangeImpactResistance(float addValue = 0f, float multiplierValue = 0f)
    {
        impactResistanceMultiplier += multiplierValue;
        impactResistanceAdditive += addValue;

        CurrentImpactResistance = Mathf.Max(0f, 
            (BaseImpactResistance + impactResistanceAdditive) 
                            * (1f + impactResistanceMultiplier));
        
    }

}
