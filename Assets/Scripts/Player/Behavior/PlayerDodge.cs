using UnityEngine;
using UnityEngine.InputSystem;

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

    public bool IsDodging {get; private set;}
    //移動中かどうか。停止中は含まれない。
    public bool IsMoving {get; private set;}
    //移動後の停止した後隙状態
    public bool IsRecovering => IsDodging && !IsMoving;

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
        //inputReaderの回避入力を監視
        if(inputReader.ConsumeDodgePressed())
        {
            player.RequestDodge();
        }
    }

    public void BeginDodge()
    {

        Vector3 direction = movement.MoveDir;

        //入力がニュートラルならプレイヤーの前方に回避させる
        if(direction.sqrMagnitude <= 0.001f)
        {
            direction = transform.forward;
            direction.y = 0f;
            direction.Normalize();
        }
  
        dodgeDirection = direction;

        Debug.Log($"回避方向:{dodgeDirection}");

        elapsedTime = 0f;
        latestDistance = 0f;

        IsDodging = true;
        IsMoving = true;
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
        IsMoving = false;
        elapsedTime = 0f;
    }

    private void UpdateRecovery(float deltaTime)
    {
        elapsedTime += deltaTime;

        if(elapsedTime >= dodgeRecoveryDuration)
        {
            EndDodge();
        }
    }
    
    public void EndDodge()
    {
        IsDodging = false;
        IsMoving = false;

        elapsedTime = 0f;
        latestDistance = 0f;
    }
    public void CancelDodge()
    {
        
    }
}
