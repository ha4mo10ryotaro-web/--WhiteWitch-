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

    //パリィで攻撃を弾いた時（自身のIsInvincibleでtrueを返した時に呼ばれる）
    public override void OnHitDisabled(
        PlayerHitData hitData)
    {
        ParryPhase successfulPhase =
            context.Parry.CurrentPhase;

        PlayerParryType parryType;

        switch (successfulPhase)
        {
            case ParryPhase.Just:
                parryType = PlayerParryType.Just;
                break;

            case ParryPhase.Parry:
            case ParryPhase.Chain:
                parryType = PlayerParryType.Normal;
                break;

            default:
                Debug.LogWarning(
                    $"Parry受付外でOnHitDisabledが呼ばれました。"
                    + $"Phase={successfulPhase}"
                );
                return;
        }

        PlayerParryData parryData =
            context.Parry.CreateParryData();

        PlayerParryResult result =
            context.Resolver.ResolveParry(
                hitData,
                parryType,
                parryData
            );

        //パリィ報酬の計算結果を各自身のステートに反映
        ApplyParryResult(hitData,result);

        switch (successfulPhase)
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
        }

        //無敵時間更新の申請
        context.Invincibility.RequestInvincibility(
            context.Parry.SuccessInvincibilityDuration,
            context.Parry
        );
    }

    private void ApplyParryResult(
        PlayerHitData hitData,
        PlayerParryResult result)
    {
        Debug.Log(
            $"ParryResult適用 | " +
            $"Type={result.ParryType} | " +
            $"Ink={result.InkRecovery} | " +
            $"Resolution={result.ResolutionBuildUp} | " +
            $"Corruption={result.CorruptionRecovery} | " +
            $"Impact={result.ParryImpact}"
        );

        SendParryResultToAttacker(hitData, result);

        // 今後の橋渡し
        //
        // context.Status.Ink.Recover(
        //     result.InkRecovery);
        //
        //
        // context.Status.Corruption.Reduce(
        //     result.CorruptionRecovery);
    }
        

    private void SendParryResultToAttacker(
        PlayerHitData hitData,
        PlayerParryResult result)
    {
        if (hitData.Attacker == null)
        {
            Debug.LogWarning(
                "Parry結果を返す攻撃者が存在しません。"
            );

            return;
        }

        IEnemyParryReceiver receiver =
            hitData.Attacker
                .GetComponentInParent<IEnemyParryReceiver>();

        if (receiver == null)
        {
            Debug.LogWarning(
                $"Parry受付口が存在しません | " +
                $"Attacker={hitData.Attacker.name}"
            );

            return;
        }

        receiver.ReceiveParry(result);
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
