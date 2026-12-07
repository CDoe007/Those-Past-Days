/// <summary>
/// 把受到的伤害翻译成受伤，并交给血量管理器结算。
/// </summary>
public interface ITakeDamage
{
    DamageResult TakeDamage(IDamage damageInfo);
}
