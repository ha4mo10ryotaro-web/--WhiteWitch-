using UnityEngine;

public enum ParryPhase
{
    None,
    Just,
    Parry,

    //パリィ成立後、次のアクションに移動するまでの入力保証時間、及び連続パリィ受付時間。
    Chain,

    //何もできないリスクの後隙。パニッシュカウンターにさせる。
    Recovery
}

//成功したパリィの種類。ParryData作成に用いる
public enum PlayerParryType
{
    Normal,
    Just
}

public sealed class PlayerParry :
    MonoBehaviour,
    IHitDisableSource
{
    [Header("Parry計算設定")]
    [SerializeField]
    private PlayerParryDefinition definition;

    //パリィデータを作成
    public PlayerParryData CreateParryData()
        {
            if (definition == null)
            {
                Debug.LogError(
                    "PlayerParryDefinitionが設定されていません。",
                    this
                );

                return default;
            }

            return new PlayerParryData(
                definition.InkRecovery,
                definition.ResolutionBuildUp,
                definition.ParryImpact,
                definition.JustInkMultiplier,
                definition.JustResolutionMultiplier,
                definition.JustImpactMultiplier,
                definition.JustCorruptionRecovery
            );
        }

    [Header("パリィ時間設定")]
    [SerializeField, Min(0f)]
    private float justDuration = 0.10f;

    [SerializeField, Min(0f)]
    private float parryDuration = 0.12f;

    [SerializeField, Min(0f)]
    private float recoveryDuration = 0.33f;

    [SerializeField, Min(0f)]
    private float chainDuration = 0.20f;

    [SerializeField, Min(0f)]
    [Tooltip("パリィ成功時の時間制無敵付与時間。この間はあらゆる行動が保証される")]
    private float successInvincibilityDuration = 0.30f;

    public float SuccessInvincibilityDuration =>
        successInvincibilityDuration;

    //後々はNormalステートと共有するステータスに？
    [SerializeField, Min(0f)]
    [Tooltip("Chain時の移動にかかる慣性。数字が大きいほどかかりにくい")] 
    private float chainMoveChangeSpeed = 5f;
    public float ChainMoveChangeSpeed => chainMoveChangeSpeed;

    public ParryPhase CurrentPhase
        { get; private set;} = ParryPhase.None;

    public bool IsParrying =>
        CurrentPhase != ParryPhase.None;



    public bool IsChain =>
        CurrentPhase == ParryPhase.Chain;

    private float phaseTimer;

    public void BeginParry()
    {
        phaseTimer = 0f;
        CurrentPhase = ParryPhase.Just;

        Debug.Log("Parry: Just受付開始");
    }

    public void UpdateParry(float deltaTime)
    {
        switch (CurrentPhase)
        {
            case ParryPhase.Just:
                UpdateJust(deltaTime);
                break;

            case ParryPhase.Parry:
                UpdateNormalParry(deltaTime);
                break;

            case ParryPhase.Chain:
                UpdateChain(deltaTime);
                break;

            case ParryPhase.Recovery:
                UpdateRecovery(deltaTime);
                break;
        }
    }

    private void UpdateJust(float deltaTime)
    {
        phaseTimer += deltaTime;

        if (phaseTimer < justDuration)
        {
            return;
        }

        //justDuration超過分はphaseTimerに持ち越させる
        phaseTimer -= justDuration;
        CurrentPhase = ParryPhase.Parry;

        Debug.Log("Parry: 通常受付開始");
    }

    private void UpdateNormalParry(float deltaTime)
    {
        phaseTimer += deltaTime;

        if (phaseTimer < parryDuration)
        {
            return;
        }

        phaseTimer -= parryDuration;
        CurrentPhase = ParryPhase.Recovery;

        Debug.Log("Parry: Recovery開始");
    }

    private void UpdateChain(float deltaTime)
    {
        phaseTimer += deltaTime;

        if (phaseTimer < chainDuration)
        {
            return;
        }

        EndParry();

        Debug.Log("Parry: Chain終了");
    }

    private void UpdateRecovery(float deltaTime)
    {
        phaseTimer += deltaTime;

        if (phaseTimer < recoveryDuration)
        {
            return;
        }

        EndParry();

        Debug.Log("Parry: Recovery終了");
    }


//OnHitDisabledからParry状態によって派生する先
    public void HandleJustParry(PlayerHitData hitData)
    {
        Debug.Log("Just Parry成功");

        BeginChain();
    }

    public void HandleNormalParry(PlayerHitData hitData)
    {
        Debug.Log("通常Parry成功");

        BeginChain();
    }

    public void HandleChainParry(PlayerHitData hitData)
    {
        Debug.Log("連続Parry成功");

        // 連続Hitを取るたびにChain受付時間を更新
        phaseTimer = 0f;
    }


    private void BeginChain()
    {
        phaseTimer = 0f;
        CurrentPhase = ParryPhase.Chain;

        Debug.Log("Parry: Chain受付開始");
    }

    public void EndParry()
    {
        phaseTimer = 0f;
        CurrentPhase = ParryPhase.None;
    }

    public void OnTimedHitDisabled(PlayerHitData hitData)
    {
        // 時間制無敵で防いだHit。
        // Parry成功計算、Chain更新、敵Reactionは行わない。
        Debug.Log("Parry由来の時間制無敵でHitを無効化");
    }
}