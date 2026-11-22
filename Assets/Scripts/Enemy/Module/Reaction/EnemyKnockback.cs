using UnityEngine;

public class EnemyKnockback : MonoBehaviour
{
    public bool IsKnocked { get; private set; }
    private EnemyMovement movement;
    private EnemyBehaviorModule behavior;
    private EnemyHealth health;


    [SerializeField, Min(0.01f)]
    private float minKnockbackSpeed = 5f;
    [SerializeField, Min(0.01f)]
    private float minDuration = 0.05f;

    [SerializeField]
    private AnimationCurve knockbackCurve =
        new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

    private Vector3 startPos;
    private Vector3 endPos;
    private float duration;
    private float elapsedTime;
    private float latestProgress;


    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        behavior = GetComponent<EnemyBehaviorModule>();
        health = GetComponent<EnemyHealth>();

        IsKnocked = false;
    }


    public bool RequestKnockback(
        Vector3 direction,
        float distance,
        float maxDuration = 0f)
    {

        if(distance <= 0f)
        {
            return false;
        }

        if (health.IsDead)
        {
            return false;
        }

        direction.y = 0f;

        if(direction.sqrMagnitude <= 0.001f)
        {
            return false;    
        }

        float duration = 
            ResolveDuration(distance, maxDuration);

        behavior.Movement.Stop();

        BeginKnockback
            (direction.normalized, distance, duration);
            
        return true;
    }


    private void BeginKnockback(
        Vector3 Direction,
        float Distance,
        float Duration
    )
    {

        startPos = transform.position;

        endPos = startPos + 
                Direction * Distance;

        duration = Mathf.Max(0f, Duration);

        elapsedTime = 0f;
        latestProgress = 0f;

        IsKnocked = true;

        movement.Stop();
        
        Debug.Log($"{name}:ノックバック開始"
                   + $"距離 = {Distance}"
                   + $"時間 = {Duration}");
    }

    private void Update()
    {
        if(!IsKnocked)
        {
            return;
        }

        elapsedTime += Time.deltaTime;

        //アニメーションの進行度(経過時間/全体時間)
        float normalizedTime =
            Mathf.Clamp01(elapsedTime / duration);

        //進行度をカーブの値に変換
        float currentProgress =
            Mathf.Clamp01(knockbackCurve.Evaluate(normalizedTime));

        //前回からの値の変化量を算出
        float progressDelta =
                currentProgress - latestProgress;

        //全体のノックバックの移動ベクトル
        Vector3 totalOffset = endPos - startPos;

        //今フレームの移動ベクトル
        Vector3 frameMovement = totalOffset * progressDelta;
        
        //実際に動かす
        ApplyMovement(frameMovement);
        //進行度更新
        latestProgress = currentProgress;

        //進行度が1以上(endPosまで移動)
        if(normalizedTime >= 1f)
        {
            EndKnocback();
        }
    }

    private void EndKnocback()
    {
        IsKnocked = false;
        latestProgress = 0f;
    }

    private float ResolveDuration(
        float distance,
        float maxDuration)
    {
        //のっそり動かないように下限のノックバック速度を設ける
        float safeSpeed = Mathf.Max
            (0.01f, minKnockbackSpeed);

        float duration =
            Mathf.Max(minDuration, distance / safeSpeed);

        //怯みのノックバック時には怯み時間内にノックバックアニメーションを終わらせる
        if(maxDuration > 0f)
        {
            duration = Mathf.Min(duration, maxDuration);
        }

        return Mathf.Max(0.001f, duration);
    }

    private void ApplyMovement(Vector3 movementAmount)
    {
        movement.ForcedMove(movementAmount);
    }

}
