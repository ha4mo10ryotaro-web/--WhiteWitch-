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

    public override bool IsInvincible()
    {
        return context.Dodge.IsMoving;
    }


    public override void Enter()
    {
        Debug.Log("Player:回避状態に入りました");
        context.Dodge.BeginDodge();
    }

    public override void Update()
    {
        context.Dodge.UpdateDodge(Time.deltaTime);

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
        //context.Dodge.EndDodge();
    }
}
