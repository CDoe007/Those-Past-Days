/// <summary>
/// 受伤值抽象，与 <see cref="IDamage"/> 一样由结算方按具体类型校验。
/// 「伤害 → 受伤」两段翻译的目的就是让类型校验真正生效。
/// </summary>
public interface IHurt;
