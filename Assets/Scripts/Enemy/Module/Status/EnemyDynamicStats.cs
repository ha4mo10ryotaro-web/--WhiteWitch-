using UnityEngine;

[DisallowMultipleComponent]
public class EnemyDynamicStats : MonoBehaviour
{
    private EnemyStatusModule status;
    private EnemyReactionModule reaction;
    private bool isInitialized = false;

    public float BaseDefence => status.Stats.Defence;
    public float CurrentDefence {get; private set;}
    private float defenceMultiplier;

    public float BaseImpactResistance => status.Stats.ImpactResistance;
    public float CurrentImpactResistance {get; private set;}
    //動的な耐衝撃値ステータス補正の倍率を保持する
    private float impactResistanceMultiplier;
    private float impactResistanceAdditive;
    
    public float BaseMoveSpeed => status.Stats.MoveSpeed;
    public float CurrentMoveSpeed {get; private set;}
    private float moveSpeedMultiplier;

    public void Initialize(EnemyStatusModule statusModule)
    {
        if(isInitialized)
        {
            return;
        }

        if(statusModule == null)
        {
            Debug.LogError($"{name}ステータスモジュールがありません");
            enabled = false;
            return;
        }

        status = statusModule;

        if(statusModule.Stats == null)
        {
            Debug.LogError($"{name}:ステータスデータが設定されていません");
            enabled = false;
            return;
        }

        InitStats();
        isInitialized = true;
    }

    private void InitStats()
    {
        CurrentDefence = status.Stats.Defence;
        defenceMultiplier = 0f;

        CurrentImpactResistance = status.Stats.ImpactResistance;
        impactResistanceMultiplier = 0f;
        impactResistanceAdditive = 0f;

        CurrentMoveSpeed = status.Stats.MoveSpeed;
        moveSpeedMultiplier = 0f;
    }

    //現在からの変化量だけ渡してもらう
    public void ChangeDefence(float addValue = 0f, float multiplierValue = 0f)
    {
        defenceMultiplier += multiplierValue;
        CurrentDefence = Mathf.Max(0f,
             (BaseDefence + addValue) * (1f + defenceMultiplier));
        
    }

    public void ChangeImpactResistance(float addValue = 0f, float multiplierValue = 0f)
    {
        impactResistanceMultiplier += multiplierValue;
        impactResistanceAdditive += addValue;

        CurrentImpactResistance = Mathf.Max(0f, 
            (BaseImpactResistance + impactResistanceAdditive) 
                            * (1f + impactResistanceMultiplier));
        
    }

    public void ChangeMoveSpeed(float addValue = 0f, float multiplierValue = 0f)
    {
        moveSpeedMultiplier += multiplierValue;
        CurrentMoveSpeed = Mathf.Max(0f, 
            (BaseMoveSpeed + addValue) * (1f + multiplierValue));
        
    }


}
