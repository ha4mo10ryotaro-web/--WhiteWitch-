using UnityEngine;

[DisallowMultipleComponent]//このスクリプトの重複を禁止する
[RequireComponent(typeof(PlayerStateMachine))]
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerCombat))]
//コントローラにコンテクストを実装させる
public sealed class PlayerController : 
    MonoBehaviour,
    IPlayerNormalContext,
    IPlayerAttackContext,
    IPlayerDodgeContext,
    IPlayerStaggerContext,
    IPlayerDeadContext
{

    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerInputReader Input { get; private set; }
    public PlayerMovement Movement {get; private set;}
    public PlayerDodge Dodge {get; private set;}
    public PlayerCombat Combat { get; private set; }
    public PlayerStatusModule Status { get; private set; }
    public PlayerReactionModule Reaction {get; private set;}



    private void Awake()
    {
        StateMachine = GetComponent<PlayerStateMachine>();
        Input = GetComponent<PlayerInputReader>();
        Movement = GetComponent<PlayerMovement>();
        Dodge = GetComponent<PlayerDodge>();
        Combat = GetComponent<PlayerCombat>();
        Status= GetComponent<PlayerStatusModule>();
        Reaction = GetComponent<PlayerReactionModule>();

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
        if(!StateMachine.CanDodge)
        {
            return;
        }
        

        StateMachine.SwitchState<PlayerDodgeState>();
    }

    public bool DisablesHit => StateMachine.IsInvincible;
}
