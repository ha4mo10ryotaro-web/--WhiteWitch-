using UnityEngine;

public class PlayerDashState : PlayerStateBase
{
    private readonly IPlayerDashContext context;
    public PlayerDashState(
    PlayerStateMachine stateMachine,
    IPlayerDashContext context) 
    : base(stateMachine)
    {
        this.context = context;
    }

    //ダッシュ時はスーパーアーマーを付与する
    public override bool HasSupreArmor()
    {
        return true;
    }

    public override void Enter()
    {
        Debug.Log("Player:ダッシュ状態開始");
    }

    public override void Update()
    {
        if(!context.Input.dodgeHeld)
        {
            StateMachine.SwitchState<PlayerNormalState>();
            return;
        }
    }
    public override void FixedUpdate()
    {
        
    }

    public override void Exit()
    {
        
    }
}
