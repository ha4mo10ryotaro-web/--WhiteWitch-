using UnityEngine;

[DisallowMultipleComponent]//このスクリプトの重複を禁止する
[RequireComponent(typeof(PlayerStateMachine))]
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(PlayerStatusModule))]
[RequireComponent(typeof(PlayerReactionModule))]
[RequireComponent(typeof(PlayerDash))]
[RequireComponent(typeof(PlayerInvincibility))]
//コントローラにコンテクストを実装させる
public sealed class PlayerController : 
    MonoBehaviour,
    IPlayerNormalContext,
    IPlayerAttackContext,
    IPlayerDodgeContext,
    IPlayerDashContext,
    IPlayerParryContext,
    IPlayerStaggerContext,
    IPlayerDeadContext
{

    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerInputReader Input { get; private set; }
    public PlayerMovement Movement {get; private set;}
    public PlayerDodge Dodge {get; private set;}
    public PlayerParry Parry {get; private set;}
    public PlayerCombat Combat { get; private set; }
    public PlayerStatusModule Status { get; private set; }
    public PlayerHitResolver Resolver {get; private set;}
    public PlayerReactionModule Reaction {get; private set;}
    public PlayerDash Dash {get; private set;}
    public PlayerInvincibility Invincibility {get; private set;}



    private void Awake()
    {
        StateMachine = GetComponent<PlayerStateMachine>();
        Input = GetComponent<PlayerInputReader>();
        Movement = GetComponent<PlayerMovement>();
        Dodge = GetComponent<PlayerDodge>();
        Parry = GetComponent<PlayerParry>();
        Combat = GetComponent<PlayerCombat>();
        Status= GetComponent<PlayerStatusModule>();
        Resolver = GetComponent<PlayerHitResolver>();
        Reaction = GetComponent<PlayerReactionModule>();
        Dash = GetComponent<PlayerDash>();
        Invincibility = GetComponent<PlayerInvincibility>();

        StateMachine.Initialize(this);
    }

    private void Start()
    {
        StateMachine.StartStateMachine<PlayerNormalState>();
    }

    public void RequestDeath()
    {
        StateMachine.SwitchState<PlayerDeadState>();
    }

    //回避要求
    public void RequestDodge()
    {
        Debug.Log("回避リクエスト受理");

        //もう回避ステート内にいるなら、回避ステートに連続回避要請（SwitchStateさせない）
        if(StateMachine.IsInState<PlayerDodgeState>())
        {
            PlayerDodgeState dodgeState =
                StateMachine.GetState<PlayerDodgeState>();
            
            dodgeState.RequestNextDodge();
            return;
        }

        //他ステートからの回避割り込み可能判定
        if(!StateMachine.CanDodge)
        {
            return;
        }

        StateMachine.SwitchState<PlayerDodgeState>();
    }

    public bool DisableHit(PlayerHitData hitData)
    {
        //Stateを跨ぐ時間制の無敵より現在Stateによる無効化が優先
        if(StateMachine.DisableHit(hitData))
        {
            return true;
        }

        if(Invincibility.DisableHit(hitData))
        {
            return true;
        }

        return false;
    }

    public bool HasSuperArmor => StateMachine.HasSuperArmor;
}
