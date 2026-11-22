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
        
    }


    public override void Update()
    {
        
    }
    public override void FixedUpdate()
    {
        
    }

    public override void Exit()
    {
        
    }
}
