/// <summary>
/// 敌人的击退管理器：把固定冲量包成 <see cref="KnockbackImpulse"/>（按 <see cref="duration"/> 线性衰减），
/// 在 <see cref="ApplyKnockback"/> 里挂上临时 <see cref="KnockbackAdd"/> 并创建 Task 定时摘除。
/// 不使用行为树 / Blackboard 组件，任何敌人（含未来无 AI 的靶子）都能直接用。
/// </summary>
[GlobalClass]
public partial class EnemyKnockbackManager : KnockbackManager
{
    [Export] float duration = 0.3f;
    [Export] Vector2 mass = Vector2.One;

    EnemyBase? enemy;

    public override void _Ready()
    {
        enemy = GetParent() as EnemyBase;
        if (enemy is null)
            GD.PushError($"{GetPath()} 必须是 EnemyBase 的子节点。");
    }

    public override KnockbackResult ApplyKnockback(ref IKnockback knockInfo)
    {
        if (enemy is null || knockInfo is not KnockbackInfoForEnemy enemyKnockInfo)
            return new KnockbackResult(false);

        var force = Scale(enemyKnockInfo.KnockbackForce);
        var seconds = Math.Max(0.0, duration);
        if (force.IsZeroApprox() || Mathf.IsZeroApprox((float)seconds))
            return new KnockbackResult(false);

        var impulse = new KnockbackImpulse(
            t => force * (1.0f - Mathf.Clamp((float)(t / seconds), 0.0f, 1.0f)),
            t => t < seconds,
            seconds);

        var attribute = GetKnockbackAttribute(enemy);
        var add = AddImpulse(attribute, impulse);
        _ = RemoveAfterDelayAsync(attribute, add, seconds);

        return new KnockbackResult(true);
    }

    Vector2 Scale(Vector2 force) => new(
        force.X / (Mathf.IsZeroApprox(mass.X) ? 1.0f : mass.X),
        force.Y / (Mathf.IsZeroApprox(mass.Y) ? 1.0f : mass.Y));
}
