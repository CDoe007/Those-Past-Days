/// <summary>
/// 玩家受到的伤害（由 <see cref="PlayerTakeDamageManager"/> 生成并交给 <see cref="PlayerHealthManager"/> 结算）。
/// 与 <see cref="HurtInfoForEnemy"/> 保持同一套语义：负数一律夹到 0。
/// </summary>
public record struct HurtInfoForPlayer(double hurtAmount) : IHurt
{
    public double HurtAmount { get; } = hurtAmount > 0 ? hurtAmount : 0;
}
