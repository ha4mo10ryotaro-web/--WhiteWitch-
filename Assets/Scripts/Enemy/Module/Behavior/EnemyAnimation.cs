using UnityEngine;

public sealed class EnemyAnimation : MonoBehaviour
{
    //移動状態
    private enum MovementAnimation
    {
        None,
        Idle,
        Move
    }

    [SerializeField]
    private Animator animator;
    [SerializeField]
    private EnemyMovement movement;

    //アニメーションIDを高速なハッシュ値で静的に保持する。文字情報を渡すよりミスが少なく軽い
    private static readonly int IdleHash =
        Animator.StringToHash("Idle");

    private static readonly int MoveHash =
        Animator.StringToHash("Move");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private MovementAnimation currentMovement;
    private bool isActionPlaying;

    [Header("アクション")]
    [SerializeField, Min(0f)]
    private float attackFadeDuration = 0.05f;

    [Header("移動")]
    [Tooltip("Moveアニメーションに移行する移動速度のしきい値")]
    [SerializeField, Min(0f)]
    private float moveBoundary = 0.1f;
    [SerializeField, Min(0f)]
    private float locomotionFadeDuration = 0.1f;

    private void Update()
    {
        //行動アニメーション再生時は移動アニメーションを行わない
        if(isActionPlaying)
        {
            return;
        }

        UpdateMovement();
    }

    public void UpdateMovement()
    {
      float thresholdSquared =
            moveBoundary * moveBoundary;

        bool isActuallyMoving =
            movement.SpeedSquared > thresholdSquared;

        MovementAnimation nextLocomotion =
            isActuallyMoving                //if条件
                ? MovementAnimation.Move    //true
                : MovementAnimation.Idle;   //false

        if (currentMovement == nextLocomotion)
        {
            return;
        }

        currentMovement = nextLocomotion;

        int nextStateHash =
            nextLocomotion == MovementAnimation.Move
                ? MoveHash
                : IdleHash;

        Play(nextStateHash, locomotionFadeDuration);
    }

    public void RestartMovement()
    {
        isActionPlaying = false;
        //noneにリセットしてから移動アニメーション再開
        currentMovement = MovementAnimation.None;
        UpdateMovement();
    }


    public void PlayIdle()
    {
        Play(IdleHash, locomotionFadeDuration);
    }

    public void PlayMove()
    {
        Play(MoveHash, locomotionFadeDuration);
    }

    public void PlayAttack()
    {
        isActionPlaying = true;

        Play(AttackHash, attackFadeDuration);
    }

    //Play(遷移先ステータス、遷移時間)
    private void Play(int stateHash, float fadeDuration)
    {
        animator.CrossFadeInFixedTime(
            stateHash,
            fadeDuration,
            0
        );
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }
#endif
}