using UnityEngine;

public class PlayerDodgeState : PlayerStateBase
{

private readonly IPlayerDodgeContext context;
    public PlayerDodgeState(
        PlayerStateMachine stateMachine,
        IPlayerDodgeContext context) 
        : base(stateMachine)
    {
        this.context = context;
    }

    public override bool IsInvincible(PlayerHitData hitData)
    {
        return context.Dodge.IsMoving;
    }
    public override void OnHitDisabled(PlayerHitData hitData)
    {
        context.Dodge.OnHitDisabled(hitData);
    }


    public override void Enter()
    {
        Debug.Log("Player:回避状態に入りました");
        context.Dodge.TryBeginDodge();
    }

    //回避ステート中に回避要請された時の再入場用入口
    public void RequestNextDodge()
    {
        if(!context.Dodge.CanChainDodge)
        {
            return;
        }

        context.Dodge.TryBeginDodge();
    }

    public override void Update()
    {
        context.Dodge.UpdateDodge(Time.deltaTime);

        //回避移動終了時に長押し条件が生きていたらダッシュに派生
        if(context.Dodge.CurrentPhase == DodgePhase.Recovery
            && context.Dodge.CanTransitionToDash)
        {
            TransitionToDash();
            return;
        }


        if(!context.Dodge.IsDodging)
        {
            StateMachine.SwitchState<PlayerNormalState>();
        }
    }

    public override void FixedUpdate()
    {   
    }

    public override void Exit()
    {
    }

    public void TransitionToDash()
    {
        //連続回避受付時間を強制終了
        context.Dodge.CancelChain();

        StateMachine.SwitchState<PlayerDashState>();
    }
}
