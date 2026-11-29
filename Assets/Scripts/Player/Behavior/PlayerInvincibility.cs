using UnityEngine;

public sealed class PlayerInvincibility : MonoBehaviour
{
    //残り無敵時間
    private float remainingTime;
    //無敵の発生源
    private IHitDisableSource currentSource;

    public bool IsActive =>
        remainingTime > 0f;

    public float RemainingTime =>
        Mathf.Max(0f, remainingTime);

    private void Update()
    {
        UpdateInvincibility(Time.deltaTime);
    }

    private void UpdateInvincibility(float deltaTime)
    {
        if (!IsActive)
        {
            return;
        }

        remainingTime -= deltaTime;

        if (remainingTime > 0f)
        {
            return;
        }

        Clear();
    }

    public bool RequestInvincibility(
        float duration,
        IHitDisableSource source)
    {
        if (duration <= 0f)
        {
            return false;
        }

        // 短い要求では現在の無敵とSourceを上書きしない。一番最後まで残る無敵リソースのみを残す
        if (duration <= remainingTime)
        {
            return false;
        }

        remainingTime = duration;
        currentSource = source;

        Debug.Log(
            $"時間制無敵を更新 | " +
            $"Duration={duration:F3} | " +
            $"Source={GetSourceName(source)}"
        );

        return true;
    }

    //DamageReceiverの参照元。無効化成功時は発生源のOnTimeDisabledを発火
    public bool DisableHit(PlayerHitData hitData)
    {
        if (!IsActive)
        {
            return false;
        }

        currentSource?.OnTimedHitDisabled(hitData);

        Debug.Log(
            $"時間制無敵でHitを無効化 | " +
            $"Remaining={RemainingTime:F3} | " +
            $"Source={GetSourceName(currentSource)}"
        );

        return true;
    }

    public void Clear()
    {
        remainingTime = 0f;
        currentSource = null;
    }

    private static string GetSourceName(
        IHitDisableSource source)
    {
        if (source == null)
        {
            return "None";
        }

        if (source is Object unityObject)
        {
            return unityObject.name;
        }

        return source.GetType().Name;
    }
}
