using UnityEngine;

public class PlayerDynamicStats : MonoBehaviour
{
    private PlayerStatusModule status;
    private bool isInitialized;
    
    public float BaseDefence => status.Stats.Defence;
    public float CurrentDefence {get; private set;}


    public float BaseMoveSpeed => status.Stats.MoveSpeed;
    public float CurrentMoveSpeed {get; private set;}
    private float MoveSpeedAdditive;
    private float MoveSpeedMultiplier;


    public float BaseDashSpeedMultiplier => status.Stats.DashSpeedMultiplier;
    public float CurrentDashSpeedMultiplier {get; private set;}
    private float DashSpeedBonus;
    private float DashSpeedRate;

    public float BaseMaxInk => status.Stats.MaxInk;
    public float CurrentMaxInk {get; private set;}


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

        CurrentMoveSpeed = BaseMoveSpeed;
        CurrentDashSpeedMultiplier = BaseDashSpeedMultiplier;
        CurrentDefence = BaseDefence;
        CurrentImpactResistance = BaseImpactResistance;

        isInitialized = true;
    }

    public void ChangeDashSpeedMultiplier(float addValue = 0f, float multiplierValue = 0f)
    {
        DashSpeedRate += multiplierValue;
        DashSpeedBonus += addValue;

        CurrentDashSpeedMultiplier = Mathf.Max(0f, 
            (BaseDashSpeedMultiplier + DashSpeedBonus) 
                                   * (1f + DashSpeedRate));
        
    }

    public void ChangeMoveSpeed(float addValue = 0f, float multiplierValue = 0f)
    {
        MoveSpeedMultiplier += multiplierValue;
        MoveSpeedAdditive += addValue;

        CurrentMoveSpeed = Mathf.Max(0f, 
            (BaseMoveSpeed + MoveSpeedAdditive) 
                          * (1f + MoveSpeedMultiplier));
        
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
