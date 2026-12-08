/// <summary>
/// 玩家的击退信息：用曲线委托描述「是否仍在击退」与「当前击退力」，
/// 并带上窗口时长，供黑板上的临时击退词条（<see cref="KnockbackAdd"/>）定时摘除。
/// 不标 <c>[GlobalClass]</c>：由 C# 直接 new，不交给 Godot 实例化。
/// </summary>
public partial class KnockbackInfoForPlayer : RefCounted, IKnockback
{
    public KnockbackInfoForPlayer(
        double duration,
        Func<double, bool> hasKnockback,
        Func<double, Vector2> getKnockbackForce)
    {
        Duration = Math.Max(0.0, duration);
        HasKnockback = hasKnockback;
        GetKnockbackForce = getKnockbackForce;
    }

    /// <summary>击退窗口时长（秒）。</summary>
    public double Duration { get; }

    public Func<double, bool> HasKnockback { get; }

    public Func<double, Vector2> GetKnockbackForce { get; }
}
