using UnityEngine;
using UnityEngine.AI;

//このスクリプトはNavMeshAgentを前提として要求します
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private EnemyStatusModule status;


    // NavMeshAgentが有効な状態で移動中かどうかを返す
    public bool IsMoving =>
        agent.isOnNavMesh && !agent.isStopped && agent.hasPath;

    public bool HasArrived
    {
        get
        {
            if (!agent.isOnNavMesh || agent.isStopped)
                return false;

            //移動経路計算中は到着判定にしない
            if(agent.pathPending)
                return false;
            //移動経路を持ってない(移動完了)
            if(!agent.hasPath)
                return true;

            // NavMeshAgentの移動先までの残り距離が停止距離以下ならTrue(到着)を返す
            return agent.remainingDistance <= agent.stoppingDistance;
        }
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        status = GetComponent<EnemyStatusModule>();

          if(status.Stats == null)
        {
            Debug.LogError(
                $"{name}:EnemyStatsDataが設定されていません",this
            );
            enabled = false;
            return;
        }

    }
    private void Start()
    {
        RefreshMoveSpeed();    
    }

    public void RefreshMoveSpeed()
    {
        agent.speed = status.DynamicStats.CurrentMoveSpeed;
    }

    // 目的地設定、ナビ開始（停止状態の解除）
    public bool MoveTo(Vector3 destination)
    {
        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning(
                $"{name} : NavMesh上に配置されていないため移動できません。"
            );
            return false;
        }

        //停止状態の終了、NavMeshAgentの移動先をdestinationに決定
        agent.isStopped = false;
        return agent.SetDestination(destination);
    }

    // ナビ終了、移動先リセット
    public void Stop()
    {
        if(!agent.isOnNavMesh)
        {
            Debug.LogWarning(
                $"{name} : NavMesh上に配置されていないため停止できません。"
            );
            return;
        }

        agent.isStopped = true;
        agent.ResetPath();

    }

    // tempPosを中心としたsampleDistanceの範囲内でのNavMesh上の有効な点を取得する
    public bool TryGetNavMeshPoint(
        Vector3 tempPos,
        float sampleDistance,
        out Vector3 result)
    {
        if (NavMesh.SamplePosition(
            tempPos,
            out NavMeshHit hit,
            sampleDistance,
            NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }

        result = tempPos;
        return false;
    }

//指定地点まで到達可能かどうかを調べる
    public bool TryGetReachablePos(
        Vector3 tempPos,
        float sampleDistance,
        out Vector3 result
    )
    {

        result = tempPos;

       if(!TryCalcPath(
        tempPos,
        sampleDistance,
        out NavMeshPath path,
        out Vector3 sampledPos
       ))
        {
            return false;
        }

        if(path.status != NavMeshPathStatus.PathComplete)
        {
            return false;
        }

        result = sampledPos;
        return true;
    }

    public bool TryGetBestReachablePos(
        Vector3 targetPos,
        float sampleDistance,
        out Vector3 reachablePos,
        out NavMeshPathStatus pathStatus)
    {
        
        reachablePos = targetPos;
        pathStatus = NavMeshPathStatus.PathInvalid;

        if(!TryCalcPath(
            targetPos,
            sampleDistance,
            out NavMeshPath path,
            out Vector3 sampledPos
       ))
        {
            return false;
        }

        pathStatus = path.status;

        switch(pathStatus)
        {
            case NavMeshPathStatus.PathComplete:
                reachablePos = sampledPos;
                return true;
            
            case NavMeshPathStatus.PathPartial:
                if(path.corners.Length == 0)
                {
                    //行き場所無し！
                    return false;
                }

                //部分経路で到達可能な最奥地点を取得する
                reachablePos =
                    path.corners[path.corners.Length - 1];
                return true;

            //同じ処理なのでreturnやbreak無しでも構わない
            case NavMeshPathStatus.PathInvalid:
            default:
                return false;
        }
    }


    //経路計算用処理
    private bool TryCalcPath(
        Vector3 targetPos,
        float sampleDistance,
        out NavMeshPath path,
        out Vector3 sampledPos
    )
    {
        path = new NavMeshPath();
        sampledPos = targetPos;

        if(!agent.isOnNavMesh)
        {
            Debug.LogWarning($"{name}:NavMesh上にいないため、経路を確認できません。");
            return false;
        }

        if(!NavMesh.SamplePosition(
            targetPos,
            out NavMeshHit hit,
            sampleDistance,
            NavMesh.AllAreas))
            {
                Debug.Log($"{name}:指定された場所{targetPos}の周囲でNavMeshを取得できませんでした。");
                return false;
            }

        sampledPos = hit.position;

        if(!agent.CalculatePath(sampledPos, path))
        {
            Debug.Log($"{name}:指定地点への経路が見当たりませんでした。");
            return false;
        }

        return true;

    }


//目的地探索用。後で探索専用クラスのみ扱えるように分離する。

    public bool MoveToRandomPoint(
        Vector3 center, float radius,
        out Vector3 point)
    {
        //探索試行回数
        const int maxAttempt = 10;
        const float sampleDistance = 2.0f;

        for(int tmp = 0; tmp < maxAttempt; tmp++)
        {

            //中心点から半径内のランダムな点を生成
            Vector2 randomCircle =
                Random.insideUnitCircle * radius;

            Vector3 randomPoint =
                center + new Vector3(
                    randomCircle.x,
                    0f,
                    randomCircle.y
                );

            //NavMesh上の有効な点を取得
            if (TryGetNavMeshPoint(
                randomPoint,
                sampleDistance,
                out point))
            {
                return true;
            }
        }

        point = center;
        return false;
    }

//帰還不能テスト用。本実装時は消す
    public void DebugWarp(Vector3 position)
    {
        if (!agent.isOnNavMesh)
        {
            return;
        }

        agent.Warp(position);
    }

//MoveToで経路作って移動ではなく、強制的に場所をずらす
    public void ForcedMove (Vector3 force)
    {
        if(!agent.isOnNavMesh)
        {
            return;
        }

        agent.Move(force);
    }

//NavMeshAgentの速度を公開
    public Vector3 Velocity
    {
        get
        {
            if(!agent.isOnNavMesh)
            {
                return Vector3.zero;
            }

            return agent.velocity;

        }
    }

    public float Speed => Velocity.magnitude;
    public float SpeedSquared => Velocity.sqrMagnitude;
}
