public interface IHitDisableSource
{
    /// <summary>
    /// このSourceが付与した時間制無敵によって
    /// Hitが無効化されたときに呼ばれる。
    /// </summary>
    void OnTimedHitDisabled(PlayerHitData hitData);
}
