//インターフェース側で4つの処理の実装を継承した全クラスに強制させる


public interface IPlayerState
{
    //回避可能な状態かどうか
    bool CanDodge();
    //ダメージを受けない状態かどうか
    bool IsInvincible(PlayerHitData hitData);
    //スーパーアーマー状態かどうか
    bool HasSupreArmor();
    //あなたが攻撃を無効化しましたよ
    void OnHitDisabled(PlayerHitData hitData);
    //ステータス変移時の処理
    void Enter();
    //ステータス間の処理
    void Update();
    void FixedUpdate();
    //ステータス終了時の処理
    void Exit();
}



//プレイヤーステータスが継承する親となるクラス
public abstract class PlayerStateBase : IPlayerState
{
    //ステータスの管理役。ステータスの遷移を仲介する。
    protected PlayerStateMachine StateMachine;

    public PlayerStateBase(PlayerStateMachine stateMachine)
    {
        StateMachine = stateMachine;
    }

    //回避の割り込み入力を受け付けるか？
    public virtual bool CanDodge()
    {
        return false;
    }

    //ステートや状態依存の無敵状態を管理させる
    public virtual bool IsInvincible(PlayerHitData hitData)
    {
        return false;
    }

    public virtual bool HasSupreArmor()
    {
        return false;
    }
    //攻撃を無効化したときのエフェクト・処理
    public virtual void OnHitDisabled(PlayerHitData hitData)
    {
    }

    //IPlayerState（インターフェース）の実装
    //abstract……処理の中身は継承した子オブジェクトに任せる
    public abstract void Enter();

    public abstract void Update();
    public abstract void FixedUpdate();

    public abstract void Exit();


}

