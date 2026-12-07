/// <summary>
/// 敌人受到的伤害（由 <see cref="EnemyTakeDamageManager"/> 生成并交给 <see cref="EnemyHealthManager"/> 结算）。
/// 负数一律夹到 0，结算方不必再做防御性判断。
/// </summary>
public record struct HurtInfoForEnemy(double hurtAmount) : IHurt
{
    public double HurtAmount { get; } = hurtAmount > 0 ? hurtAmount : 0;
}
