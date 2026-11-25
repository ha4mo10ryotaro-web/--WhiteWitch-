using UnityEngine;

public class PlayerParryState : PlayerStateBase
{
   private readonly IPlayerParryContext context;
    public PlayerParryState(
        PlayerStateMachine stateMachine,
        IPlayerParryContext context) 
        : base(stateMachine)
    {
        this.context = context;
    }

    //Chain状態中もNormal移動をさせるため
    private Vector3 currentMoveDirection;

    public override bool CanDodge()
    {
        return context.Parry.CurrentPhase
            == ParryPhase.Chain
            && context.Dodge.CanStartDodge;
    }
    
    //敵の攻撃がパリィ可能だったら攻撃を無効化する。
    public override bool IsInvincible(PlayerHitData hitData)
    {
        if (!hitData.IsParryable)
        {
            return false;
        }

        return context.Parry.CurrentPhase
            is ParryPhase.Just
            or ParryPhase.Parry
            or ParryPhase.Chain;
    }

    public override void OnHitDisabled(PlayerHitData hitData)
    {
        switch (context.Parry.CurrentPhase)
        {
            case ParryPhase.Just:
                context.Parry.HandleJustParry(hitData);
                break;

            case ParryPhase.Parry:
                context.Parry.HandleNormalParry(hitData);
                break;

            case ParryPhase.Chain:
                context.Parry.HandleChainParry(hitData);
                break;

            default:
                Debug.LogWarning(
                    $"Parry受付外でOnHitDisabledが呼ばれました。"
                    + $"Phase={context.Parry.CurrentPhase}"
                );
                return;
        }

        //時間制無敵付与申請
        context.Invincibility.RequestInvincibility
            (context.Parry.SuccessInvincibilityDuration,
             context.Parry);

    }
    

    public override void Enter()
    {
        currentMoveDirection = Vector3.zero;

        context.Parry.BeginParry();

        Debug.Log("Player:Parry状態開始");
    }

    public override void Update()
    {
        context.Parry.UpdateParry(Time.deltaTime);

        if (context.Parry.CurrentPhase == ParryPhase.Chain)
        {
            UpdateChainMovement();

            //Chain状態から他ステートへの遷移要求
            if(TryTransitionFromChain())
            {
                return;
            }
        }

        if (!context.Parry.IsParrying)
        {
            StateMachine
                .SwitchState<PlayerNormalState>();

            return;
        }
    }

    //chain状態時の通常移動。アニメーション保証はついていない
    private void UpdateChainMovement()
    {
        Vector3 targetDirection =
            context.Movement.ToCameraRelative(
                context.Input.MoveInput
            );

        currentMoveDirection =
            context.Movement.MoveDirectionTowards(
                currentMoveDirection,
                targetDirection,
                context.Parry.ChainMoveChangeSpeed,
                Time.deltaTime
            );

        float moveSpeed =
            context.Status.Stats.MoveSpeed;

        context.Movement.MoveHorizontal(
            currentMoveDirection,
            moveSpeed,
            Time.deltaTime
        );
    }

    //現在はAttackフェーズへの移行のみ
    private bool TryTransitionFromChain()
    {
        if (!context.Input.ConsumeAttackPressed())
        {
            return false;
        }

        if (!context.Combat.PrepareDefaultAttack())
        {
            return false;
        }

        StateMachine
            .SwitchState<PlayerAttackState>();

        return true;
    }

    public override void FixedUpdate()
    {
    }

   public override void Exit()
    {
        currentMoveDirection = Vector3.zero;
        context.Parry.EndParry();

        Debug.Log("Player:Parry状態終了");
    }

}
