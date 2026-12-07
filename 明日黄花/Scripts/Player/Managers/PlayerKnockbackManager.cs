/// <summary>
/// 玩家的击退管理器：逐物理帧采样 <see cref="KnockbackInfoForPlayer"/> 的曲线，
/// 把当前击退力写进 <see cref="Player.KnockbackVelocity"/>（与 <see cref="Player.Speed"/> 分离）。
/// </summary>
[GlobalClass]
public partial class PlayerKnockbackManager : KnockbackManager
{
    [Export] Vector2 mass = Vector2.One;

    Player? player;

    public Player Player => player!;
    KnockbackInfoForPlayer? activeKnockback;
    double elapsedTime;

    public void Setup(Player _player)
    {
        player = _player;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Player is null || activeKnockback is null)
            return;

        elapsedTime += Mathf.Max(0.0, delta);
        if (!activeKnockback.HasKnockback(elapsedTime))
        {
            Player.ApplyKnockback(Vector2.Zero);
            activeKnockback = null;
            elapsedTime = 0.0;
            return;
        }

        Player.ApplyKnockback(Scale(activeKnockback.GetKnockbackForce(elapsedTime)));
    }

    public override KnockbackResult ApplyKnockback(ref IKnockback knockInfo)
    {
        if (Player is null
            || knockInfo is not KnockbackInfoForPlayer playerKnockback
            || playerKnockback.HasKnockback is null
            || playerKnockback.GetKnockbackForce is null
            || !playerKnockback.HasKnockback(0.0))
            return new KnockbackResult(false);

        activeKnockback = playerKnockback;
        elapsedTime = 0.0;
        Player.ApplyKnockback(Scale(playerKnockback.GetKnockbackForce(0.0)));
        return new KnockbackResult(true);
    }

    Vector2 Scale(Vector2 force) => new(
        force.X / (Mathf.IsZeroApprox(mass.X) ? 1.0f : mass.X),
        force.Y / (Mathf.IsZeroApprox(mass.Y) ? 1.0f : mass.Y));
}
