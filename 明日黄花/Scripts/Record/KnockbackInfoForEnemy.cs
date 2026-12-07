/// <summary>
/// 敌人的击退信息：固定冲量，由 <see cref="EnemyKnockbackManager"/> 按固定时长线性衰减。
/// 不标 <c>[GlobalClass]</c>：由 C# 直接 new，不交给 Godot 实例化。
/// </summary>
public partial class KnockbackInfoForEnemy(Vector2 knockbackForce) : RefCounted, IKnockback
{
    public Vector2 KnockbackForce { get; } = knockbackForce;
}
