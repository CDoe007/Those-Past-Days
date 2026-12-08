/// <summary>
/// 受伤值抽象，与 <see cref="IDamage"/> 一样由结算方按具体类型校验。
/// 「伤害 → 受伤」两段翻译的目的就是让类型校验真正生效。
/// </summary>
public interface IHurt
{
    /// <summary>本次受伤的数值；具体载荷（<see cref="HurtInfoForEnemy"/> / <see cref="HurtInfoForPlayer"/>）在构造时已夹到非负。</summary>
    double HurtAmount { get; }
}
