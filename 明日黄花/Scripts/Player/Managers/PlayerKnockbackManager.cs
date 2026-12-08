/// <summary>
/// 玩家的击退管理器：把曲线击退包成 <see cref="KnockbackImpulse"/>（采样 <see cref="KnockbackInfoForPlayer"/> 的委托），
/// 在 <see cref="ApplyKnockback"/> 里挂上临时 <see cref="KnockbackAdd"/> 并创建 Task 定时摘除。
/// </summary>
[GlobalClass]
public partial class PlayerKnockbackManager : KnockbackManager
{
    [Export] Vector2 mass = Vector2.One;

    Player? player;

    public void Setup(Player _player) => player = _player;

    public override KnockbackResult ApplyKnockback(ref IKnockback knockInfo)
    {
        if (player is null
            || knockInfo is not KnockbackInfoForPlayer playerKnockback
            || playerKnockback.HasKnockback is null
            || playerKnockback.GetKnockbackForce is null
            || !playerKnockback.HasKnockback(0.0))
            return new KnockbackResult(false);

        var impulse = new KnockbackImpulse(
            t => Scale(playerKnockback.GetKnockbackForce(t)),
            playerKnockback.HasKnockback,
            playerKnockback.Duration);

        var attribute = GetKnockbackAttribute(player);
        var add = AddImpulse(attribute, impulse);
        _ = RemoveAfterDelayAsync(attribute, add, playerKnockback.Duration);

        return new KnockbackResult(true);
    }

    Vector2 Scale(Vector2 force) => new(
        force.X / (Mathf.IsZeroApprox(mass.X) ? 1.0f : mass.X),
        force.Y / (Mathf.IsZeroApprox(mass.Y) ? 1.0f : mass.Y));
}
