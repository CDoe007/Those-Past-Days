/// <summary>
/// 玩家的击退信息：用曲线委托描述「是否仍在击退」与「当前击退力」，
/// 由 <see cref="PlayerKnockbackManager"/> 逐物理帧采样。
/// 不标 <c>[GlobalClass]</c>：由 C# 直接 new，不交给 Godot 实例化。
/// </summary>
public partial class KnockbackInfoForPlayer : RefCounted, IKnockback
{
    public KnockbackInfoForPlayer(Func<double, bool> hasKnockback, Func<double, Vector2> getKnockbackForce)
    {
        HasKnockback = hasKnockback;
        GetKnockbackForce = getKnockbackForce;
    }

    public Func<double, bool> HasKnockback { get; }

    public Func<double, Vector2> GetKnockbackForce { get; }
}
