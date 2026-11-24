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

    private Vector3 dashDirection;
    
    //ダッシュ時はスーパーアーマーを付与する
    public override bool HasSupreArmor()
    {
        return true;
    }

    public override void Enter()
    {
        Vector3 inputDirection =  
            context.Movement.ToCameraRelative(context.Input.MoveInput);

        dashDirection = context.Dash.BeginDash(inputDirection);

        Debug.Log("Player:ダッシュ状態開始");
    }

    public override void Update()
    {
        if(!context.Input.dodgeHeld)
        {
            StateMachine.SwitchState<PlayerNormalState>();
            return;
        }

        Vector3 targetDirection =
            context.Movement.ToCameraRelative(
                context.Input.MoveInput);

        dashDirection =
            context.Movement.RotateDirectionTowards(
                dashDirection,
                targetDirection,
                context.Dash.TurnSpeed,
                Time.deltaTime);

        float dashSpeed =
            context.Status.DynamicStats.CurrentDashSpeedMultiplier
            * context.Status.DynamicStats.CurrentDashSpeedMultiplier;

        context.Movement.MoveHorizontal(
            dashDirection,
            dashSpeed,
            Time.deltaTime
        );
    }
    public override void FixedUpdate()
    {
        
    }

    public override void Exit()
    {
        context.Dash.EndDash();
        dashDirection = Vector3.zero;
    }
}
