/// <summary>
/// 伤害计算词条：在 <see cref="TakeDamageManager.TakeDamage"/> 里、翻译成 <see cref="IHurt"/> 之前按顺序执行。
/// 与 <see cref="HurtCalculate"/> 对称：上一环返回的伤害是下一环的输入；返回 null 取消本次伤害。
/// </summary>
public abstract class DamageCalculate : Modifier
{
    /// <param name="healthManager">受击方的血量管理器。</param>
    /// <param name="damageInfo">上一环产出的伤害载荷。</param>
    /// <returns>改写后的伤害；返回 null 取消本次伤害：不扣血、不派发 <see cref="AfterHurt"/>、不结算击退。</returns>
    public abstract IDamage? CalculateDamage(HealthManager healthManager, IDamage damageInfo);
}
