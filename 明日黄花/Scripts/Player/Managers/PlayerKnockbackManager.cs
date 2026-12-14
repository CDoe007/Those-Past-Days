/// <summary>
/// 玩家的击退管理器：把曲线击退包成 <see cref="KnockbackUpdate"/>（采样 <see cref="KnockbackInfoForPlayer"/> 的委托），
/// 挂到宿主的 <see cref="CombatUpdate"/> 桶里，由词条在窗口结束后自行摘除。
/// </summary>
[GlobalClass]
public partial class PlayerKnockbackManager : KnockbackManager
{
    [Export] Vector2 mass = Vector2.One;

    public override KnockbackResult ApplyKnockback(ref IKnockback knockInfo)
    {
        if (knockInfo is not KnockbackInfoForPlayer playerKnockback
            || playerKnockback.HasKnockback is null
            || playerKnockback.GetKnockbackForce is null
            || !playerKnockback.HasKnockback(0.0))
            return new KnockbackResult(false);

        var knockbackUpdate = new KnockbackUpdate(t => Scale(playerKnockback.GetKnockbackForce(t)), playerKnockback.HasKnockback);
        Combatant.ModifierContainer.AddModifier<CombatUpdate>(knockbackUpdate);


        return new KnockbackResult(true);
    }

    Vector2 Scale(Vector2 force) => new(
        force.X / (Mathf.IsZeroApprox(mass.X) ? 1.0f : mass.X),
        force.Y / (Mathf.IsZeroApprox(mass.Y) ? 1.0f : mass.Y));
}
