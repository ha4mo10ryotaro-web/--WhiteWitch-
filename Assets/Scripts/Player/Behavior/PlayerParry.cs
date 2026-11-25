using UnityEngine;

public sealed class PlayerParry :
    MonoBehaviour,
    IHitDisableSource
{
    public void OnTimedHitDisabled(PlayerHitData hitData)
    {
        // 時間制無敵で防いだHit。
        // Parry成功計算、Chain更新、敵Reactionは行わない。
        // 将来、無敵Hit用VFXやSEだけ実行可能。
    }
}