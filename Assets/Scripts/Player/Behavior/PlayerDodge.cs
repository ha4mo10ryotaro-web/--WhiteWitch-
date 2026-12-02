using UnityEngine;

//回避フェーズの種類を公開
public enum DodgePhase
{
    None,
    Moving,
    Recovery,
    Cooldown
}


public class PlayerDodge : MonoBehaviour
{
    private PlayerMovement movement;
    private PlayerInputReader inputReader;
    private PlayerController player;

    [Header("回避設定")]
    [SerializeField, Min(0f)] private float dodgeDistance = 3.0f;
    [Tooltip("回避移動にかかる時間。絶対無敵")]
    [SerializeField,Min(0f)] private float dodgeMoveDuration = 0.16f;
    [Tooltip("回避後の後隙時間。移動できない")]
    [SerializeField,Min(0f)] private float dodgeRecoveryDuration = 0.10f;
    [SerializeField]
     private AnimationCurve dodgeMoveCurve
             = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

    [Header("連続回避")]
    [SerializeField, Min(1)] private int baseMaxDodgeCount = 2;
    //後々アセット補正を入れられる幅を持たせる
    public int MaxDodgeCount => baseMaxDodgeCount;
    private int currentDodgeCount;
    [SerializeField, Min(0f)] private float dodgeChainAccept = 0.10f;
    private float chainAcceptTimer;
    [SerializeField, Min(0f)] private float dodgeCooldown = 0.50f;
    private float cooldownTimer;
    //クールダウン移行待機状態
    private bool cooldownWaiting;

    //残りクールタイムの割合。UI表示用に公開。
    public float NormalizedCooldownRemaining
    {
        get
        {
            if (dodgeCooldown <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(
                cooldownTimer / dodgeCooldown
            );
        }
    }


    //連鎖回避の割り込み可能判定
    public bool CanChainDodge => 
        currentDodgeCount < MaxDodgeCount
        && chainAcceptTimer > 0f
        && !IsMoving;

    private bool canTransitionToDash;
    //ダッシュ状態へ遷移可能か
    public bool CanTransitionToDash => canTransitionToDash;

    public DodgePhase CurrentPhase {get; private set;}
    public bool IsMoving =>
        CurrentPhase == DodgePhase.Moving;

    public bool IsRecovering =>
        CurrentPhase == DodgePhase.Recovery;

    public bool IsOnCooldown =>
        CurrentPhase == DodgePhase.Cooldown;

    public bool IsDodging =>
        CurrentPhase == DodgePhase.Moving ||
        CurrentPhase == DodgePhase.Recovery;


    private float elapsedTime;
    private Vector3 dodgeDirection;
    private float latestDistance;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        inputReader = GetComponent<PlayerInputReader>();
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        //ステートが切り替わっても動かすためDodgeState用ではなく通常Updateに入れる
        UpdateChainAccept();
        UpdateCooldown();

        //inputReaderの回避入力を監視
        if(inputReader.ConsumeDodgePressed())
        {
            player.RequestDodge();
        }
    }

    private void UpdateChainAccept()
    {
        if(chainAcceptTimer <= 0f)
        {
            return;
        }

        chainAcceptTimer -= Time.deltaTime;

        if(chainAcceptTimer <= 0f)
        {
            Debug.Log("連続回避受付時間終了");

            chainAcceptTimer = 0f;
            canTransitionToDash = false;

            InformConditionChanged();

            if(IsRecovering)
            {
                cooldownWaiting = true;
                return;
            }

            BeginCooldown();
        }
    }

    //連続回避受付を強制終了する。特定ステートへの変移など。
    public void CancelChain()
    {
        //リセット済みなら何もしない
        if(currentDodgeCount <= 0
            && chainAcceptTimer <= 0f
            && CurrentPhase == DodgePhase.None)
        {
            return;
        }

        //受付時間終了
        chainAcceptTimer = 0f;

        //ダッシュ移行権も吐き
        canTransitionToDash = false;

        //Movement進行状況もリセット
        elapsedTime = 0f;
        latestDistance = 0f;

        //回避カウントは残す
        BeginCooldown();

        Debug.Log($"連続回避受付強制終了:Count={currentDodgeCount} / {MaxDodgeCount}");

    }


    private void BeginCooldown()
    {
        cooldownTimer = dodgeCooldown;
        CurrentPhase = DodgePhase.Cooldown;

        chainAcceptTimer = 0f;
        canTransitionToDash = false;

        InformConditionChanged();
    }

    private void UpdateCooldown()
    {
        if(cooldownTimer <= 0f)
        {
            return;
        }

        cooldownTimer -= Time.deltaTime;

        //まだクールダウンを消費しきってない
        if(cooldownTimer > 0f)
        {
            return;
        }

        cooldownTimer = 0f;
        currentDodgeCount = 0;
        CurrentPhase = DodgePhase.None;

        InformConditionChanged();

        Debug.Log("回避クールタイム明け");
    }


    public bool CanStartDodge
    {
        get
        {
            if(IsOnCooldown)
            {
                return false;
            }

            //連続回避可能判定
            if(currentDodgeCount > 0)
            {
                return CanChainDodge;
            }

            //新規回避
            return true;
        }
    }

    public bool TryBeginDodge()
    {
        if(!CanStartDodge)
        {
            Debug.Log("回避開始が拒否されました");
            return false;
        }

        BeginDodge();
        return true;
  
    }


    private void BeginDodge()
    {

        Vector3 direction = movement.ToCameraRelative(inputReader.MoveInput);

        //入力がニュートラルならプレイヤーの前方に回避させる
        if(direction.sqrMagnitude <= 0.001f)
        {
            direction = transform.forward;
            direction.y = 0f;
            direction.Normalize();
        }

        //連鎖時なども毎回方向は取り直す
        dodgeDirection = direction;

        chainAcceptTimer = 0f;

        elapsedTime = 0f;
        latestDistance = 0f;

        //ホールド判定は最終回避開始時から
        canTransitionToDash = inputReader.dodgeHeld;

        CurrentPhase = DodgePhase.Moving;

        currentDodgeCount++;

        InformConditionChanged();

        Debug.Log(
            $"回避開始{currentDodgeCount} / {MaxDodgeCount}" + 
            $"回避方向:{dodgeDirection}");
    }

    public void UpdateDodge(float deltaTime)
    {
        if(!IsDodging)
        {
            return;
        }

        if(IsMoving)
        {
            UpdateMovement(deltaTime);
            return;
        }

        UpdateRecovery(deltaTime);
    }

    private void UpdateMovement(float deltaTime)
    {
        //Moving中に一度でもホールド解除されたらダッシュに移行する権利を失う
        if(!inputReader.dodgeHeld)
        {
            canTransitionToDash = false;
        }
        
        elapsedTime += deltaTime;

        //経過時間を進行度に変換
        float normalizedTime =
            Mathf.Clamp01(elapsedTime / dodgeMoveDuration);

        //進行度をアニメーションカーブの値に変換
        float evaluatedDistance =
            dodgeMoveCurve.Evaluate(normalizedTime) * dodgeDistance;

        //前フレームとの変化量を算出
        float deltaDistance =
            evaluatedDistance - latestDistance;

        //ベクトルに変換して動かす
        movement.Move(
            dodgeDirection * deltaDistance
        );

        latestDistance = evaluatedDistance;

        if (normalizedTime >= 1f)
        {
            StartRecovery();
        }
    }
    
    private void StartRecovery()
    {
        CurrentPhase = DodgePhase.Recovery;
        elapsedTime = 0f;

        //まだ連続回避が可能なら
        if(currentDodgeCount < MaxDodgeCount)
        {
            //後隙と同時に連続回避受付タイマー開始
            chainAcceptTimer = dodgeChainAccept;

            InformConditionChanged();
            return;
        }

        cooldownWaiting = true;

        InformConditionChanged();
    }

    private void UpdateRecovery(float deltaTime)
    {
        elapsedTime += deltaTime;

        if(elapsedTime >= dodgeRecoveryDuration)
        {
            EndRecovery();
        }
    }
    
    //後隙が終わっただけ。連鎖回避受付などは残る
    public void EndRecovery()
    {
        elapsedTime = 0f;
        latestDistance = 0f;

        if(cooldownWaiting)
        {
            cooldownWaiting = false;
            BeginCooldown();
            return;
        }
        
        CurrentPhase = DodgePhase.None;

        InformConditionChanged();

    }

    //回避で攻撃を躱した時の処理
    public void OnHitDisabled(PlayerHitData hitData)
    {
        //回避成功エフェクトなどを処理する
    }

    private void InformConditionChanged()
    {   //Dodge内の状態が変わったら回避の可否を評価させる
        player.RefreshDodgeAvailability();
    }
}
