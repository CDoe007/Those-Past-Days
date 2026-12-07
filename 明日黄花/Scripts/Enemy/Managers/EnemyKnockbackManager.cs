/// <summary>
/// 敌人的击退管理器：接收固定冲量，按 <see cref="duration"/> 线性衰减后写入
/// <see cref="EnemyBase.KnockbackVelocity"/>，与敌人自身的运动速度分离。
/// 不使用行为树 / Blackboard，任何敌人（含未来无 AI 的靶子）都能直接用。
/// </summary>
[GlobalClass]
public partial class EnemyKnockbackManager : KnockbackManager
{
    [Export] float duration = 0.3f;
    [Export] Vector2 mass = Vector2.One;

    EnemyBase? enemy;
    Vector2 force;
    double elapsed;

    public override void _Ready()
    {
        enemy = GetParent() as EnemyBase;
        if (enemy is null)
            GD.PushError($"{GetPath()} 必须是 EnemyBase 的子节点。");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (enemy is null)
            return;

        if (force.IsZeroApprox())
            return;

        elapsed += Mathf.Max(0.0, delta);
        if (elapsed >= duration)
        {
            force = Vector2.Zero;
            elapsed = 0.0;
            enemy.ApplyKnockback(Vector2.Zero);
            return;
        }

        var progress = Mathf.Clamp((float)(elapsed / duration), 0.0f, 1.0f);
        enemy.ApplyKnockback(force * (1.0f - progress));
    }

    public override KnockbackResult ApplyKnockback(ref IKnockback knockInfo)
    {
        if (enemy is null || knockInfo is not KnockbackInfoForEnemy enemyKnockInfo)
            return new KnockbackResult(false);

        if (enemyKnockInfo.KnockbackForce.IsZeroApprox())
            return new KnockbackResult(false);

        force = new Vector2(
            enemyKnockInfo.KnockbackForce.X / (Mathf.IsZeroApprox(mass.X) ? 1.0f : mass.X),
            enemyKnockInfo.KnockbackForce.Y / (Mathf.IsZeroApprox(mass.Y) ? 1.0f : mass.Y));
        elapsed = 0.0;
        enemy.ApplyKnockback(force);
        return new KnockbackResult(true);
    }
}
