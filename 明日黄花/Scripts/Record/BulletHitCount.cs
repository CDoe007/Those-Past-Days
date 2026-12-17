/// <summary>
/// 子弹已结算的命中目标数。由命中计数词条写入、穿透比较词条读取，属于子弹黑板上的单发状态。
/// </summary>
public readonly record struct BulletHitCount(int Count);
