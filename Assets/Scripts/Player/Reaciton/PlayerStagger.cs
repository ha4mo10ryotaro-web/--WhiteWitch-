using UnityEngine;

public class PlayerStagger : MonoBehaviour
{
    public bool IsStaggered { get; private set; }
	private bool HasStaggerProtection => protectionTimer > 0f;

	//怯みタイマーがスタートしたか？
	//保護タイマーの開始を揃える為の判定
	private bool hasCalledBegin;

	private float multiplier => status.Stats.PostImpactResistanceMultiplier;
	private float totalMultiplier;

    private float staggerTimer;
	private float protectionTimer;

	private float protectionDuration => status.Stats.PostStaggerProtectionDuration;

	
	private PlayerStatusModule status;
	private PlayerCombat combat;
	private PlayerMovement movement;
	private PlayerStateMachine stateMachine;


    public void Initialize()
    {

		status = GetComponent<PlayerStatusModule>();
        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        stateMachine = GetComponent<PlayerStateMachine>();

		IsStaggered = false;
		hasCalledBegin = false;

        staggerTimer = 0f;
		protectionTimer = 0f;

		totalMultiplier = 0f;

    }

	
	 public bool RequestStagger(float duration)
    {
		if(duration <= 0f)
		{
			return false;
		}

        if (status.Health.IsDead)
        {
            return false;
        }

		// スーパーアーマー実装時に追加
        // if (status.HasSuperArmor)
        // {
        //     return false;
        // }

        combat.CancelAttack();
		movement.Stop();

		//時間の長い方に更新
		staggerTimer = Mathf.Max(staggerTimer, duration);

		float totalProtectionDuration =
			duration + Mathf.Max(0f, protectionDuration);

		protectionTimer = 
			Mathf.Max(protectionTimer, totalProtectionDuration);

		status.DynamicStats.ChangeImpactResistance
			(multiplierValue : multiplier);
		
		totalMultiplier += multiplier;

		//まだ怯みステータスに移行してないなら
		if(!stateMachine.IsInState<PlayerStaggerState>())
		{
        	stateMachine.SwitchState<PlayerStaggerState>();
		}

		return true;
    }

    public void Begin()
    {
		if(IsStaggered)
		{
			return;
		}

        Debug.Log($"{name}:怯み開始。{staggerTimer}秒");

        IsStaggered = true;
		hasCalledBegin = true;

    }

	//True = 怯み終了
    public void Update()
    {
		//Beginが呼ばれるまではお互い走らせない
		if(!hasCalledBegin)
		{
			return;
		}

		float deltaTime = Time.deltaTime;

		UpdateStagger(deltaTime);
		UpdateProtection(deltaTime);

		if(!(IsStaggered || HasStaggerProtection))
		{
			hasCalledBegin = false;
		}
    }

	public void UpdateStagger(float deltaTime)
	{
		if(!IsStaggered)
        {
            return;
        }

		staggerTimer -= deltaTime;

        if(staggerTimer > 0f)
        {
            return;
        }

		EndStagger();
	}

	private void UpdateProtection(float deltaTime)
	{
		if(!HasStaggerProtection)
		{
			return;
		}

		protectionTimer -= deltaTime;

		if(protectionTimer > 0f)
		{
			return;
		}

		EndProtection();
	}


	private void EndStagger()
    {
        IsStaggered = false;

		staggerTimer = 0f;

		Debug.Log("Player:怯み終了");
    }

	private void EndProtection()
	{
		protectionTimer = 0f;

		status.DynamicStats.ChangeImpactResistance
			(multiplierValue : -totalMultiplier);

		totalMultiplier = 0f;
	}

	public void CancelAll()
	{
        IsStaggered = false;
		hasCalledBegin = false;
		
        staggerTimer = 0f;

        protectionTimer = 0f;

        status.DynamicStats.ChangeImpactResistance
            (multiplierValue : -totalMultiplier);
        totalMultiplier = 0f;

		Debug.Log("Player:怯み強制終了");		
	}


}
