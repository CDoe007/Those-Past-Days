/// <summary>
/// 子弹销毁原因，供 <see cref="IBulletDespawn"/> 词条区分处理。
/// </summary>
public enum DespawnReason
{
    /// <summary>寿命耗尽。</summary>
    Lifetime,

    /// <summary>命中目标后耗尽。</summary>
    Hit,

    /// <summary>飞出场景边界。</summary>
    OutOfScreen,

    /// <summary>被词条或宿主主动销毁。</summary>
    Manual,
}
