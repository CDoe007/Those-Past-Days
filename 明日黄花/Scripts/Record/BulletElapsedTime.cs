/// <summary>
/// 子弹已存在的时间（秒）。由计时词条写入、比较词条读取，属于子弹黑板上的单发状态。
/// </summary>
public readonly record struct BulletElapsedTime(double Seconds);
