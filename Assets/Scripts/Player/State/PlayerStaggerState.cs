using UnityEngine;

public class PlayerStaggerState : PlayerStateBase

{    private readonly IPlayerStaggerContext context;

    public PlayerStaggerState(
        PlayerStateMachine stateMachine,
        IPlayerStaggerContext context) 
        : base(stateMachine)
    {
        this.context = context;
    }
    public override void Enter()
    {
        Debug.Log("Player:怯み状態開始");
        context.Reaction.Stagger.Begin();
    }
    //StaggerState自体は怯み時間を知らない。ステータスの管理のみ。
    public override void Update()
    {
        context.Input.ClearPressedInputs();

        //StaggerStateは怯み時間を管理せず、IsStaggeredを監視しステート遷移のみ担当する。
        if(context.Reaction.Stagger.IsStaggered)
        {
            return;
        }

        if(context.Status.Health.IsDead)
        {
            StateMachine.SwitchState<PlayerDeadState>();
            return;
        }

        StateMachine.SwitchState<PlayerNormalState>();
    }
    public override void FixedUpdate()
    {
    }
    public override void Exit()
    {
        context.Input.ClearPressedInputs();
    }
}
