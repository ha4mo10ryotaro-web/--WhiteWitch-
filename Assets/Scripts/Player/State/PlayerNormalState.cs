using UnityEngine;

public class PlayerNormalState : PlayerStateBase
{   

    private readonly IPlayerNormalContext context;
    public PlayerNormalState(
        PlayerStateMachine stateMachine,
        IPlayerNormalContext context) 
        : base(stateMachine)
    {
        this.context = context;
    }
    private Vector3 currentMoveDirection;

    //入力ベクトルの変移速度。
    private float directionChangeSpeed = 5f;

    //回避状態に遷移可能かどうか聞く
    public override bool CanDodge()
    {
        return context.Dodge.CanStartDodge;
    }

    public override void Enter()
    {
        Debug.Log("Player:Normal状態開始");

        currentMoveDirection = Vector3.zero;
    }

    public override void Update()
    {
        //入力をカメラ視点に変換
        Vector3 targetDirection = 
            context.Movement.ToCameraRelative(context.Input.MoveInput);

        //現在・入力された移動方向をもとに進行方向を更新
        currentMoveDirection =
            context.Movement.MoveDirectionTowards(
                    currentMoveDirection,
                    targetDirection,
                    directionChangeSpeed,
                    Time.deltaTime);

        float moveSpeed = context.Status.Stats.MoveSpeed;

        context.Movement.MoveHorizontal
            (currentMoveDirection,moveSpeed, Time.deltaTime);

        //攻撃よりもパリィ入力が優先
        if(context.Input.ConsumeParryPressed())
        {
            Debug.Log("NormalStateがParry受理を受け取りました");

            StateMachine.SwitchState<PlayerParryState>();

            return;
        }

        if(context.Input.ConsumeAttackPressed())
        {
            Debug.Log("NormalStateが攻撃受理を受け取りました");

            if(context.Combat.PrepareDefaultAttack())
            {
                StateMachine.SwitchState<PlayerAttackState>();

                return;
            }
        }

      
        return;

    }
    public override void FixedUpdate()
    {

        return;
    }
    public override void Exit()
    {
        //入力バッファを持たせたい遷移がしたい時は各SwitchState前で入力クリアを行わせる
        context.Input.ClearPressedInputs();
        currentMoveDirection = Vector3.zero;
    }
}
