/// <summary>
/// 一次击退的冲量（A）：只在创建时记下时间，<see cref="GetSpeed"/> 按「创建时间 + 当前时间」动态算剩余速度，
/// 因此不需要逐帧推动或额外计时器；过期后返回 <see cref="Vector2.Zero"/>。
/// 由 <see cref="KnockbackAdd"/> 依赖注入后求和，多个冲量自然叠加；<see cref="DurationSeconds"/> 供管理器定时摘除词条。
/// </summary>
public sealed class KnockbackImpulse
{
    readonly Func<double, Vector2> getSpeed;
    readonly Func<double, bool> isActive;
    readonly double startedMsec;

    /// <param name="getSpeed">按已持续秒数给出当前速度。</param>
    /// <param name="isActive">按已持续秒数判断是否仍在击退窗口内。</param>
    /// <param name="durationSeconds">击退窗口总时长，用于定时摘除叠加词条。</param>
    public KnockbackImpulse(Func<double, Vector2> getSpeed, Func<double, bool> isActive, double durationSeconds)
    {
        this.getSpeed = getSpeed;
        this.isActive = isActive;
        DurationSeconds = Math.Max(0.0, durationSeconds);
        startedMsec = Time.GetTicksMsec();
    }

    /// <summary>击退窗口总时长（秒）。</summary>
    public double DurationSeconds { get; }

    /// <summary>自创建以来的秒数。</summary>
    public double ElapsedSeconds => Math.Max(0.0, (Time.GetTicksMsec() - startedMsec) / 1000.0);

    /// <summary>是否仍在击退窗口内。</summary>
    public bool IsActive => isActive(ElapsedSeconds);

    /// <summary>读取时刻的击退速度；过期后为 0。</summary>
    public Vector2 GetSpeed() => IsActive ? getSpeed(ElapsedSeconds) : Vector2.Zero;
}
