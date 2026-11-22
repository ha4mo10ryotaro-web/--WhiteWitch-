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



    public override void Enter()
    {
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
