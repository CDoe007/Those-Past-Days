/// <summary>
/// 伤害值抽象，与 <see cref="IHurt"/> 对称：由结算方按具体类型校验敌我配对。
/// </summary>
public interface IDamage : IHitInfo
{
    /// <summary>本次伤害的数值。</summary>
    double Amount { get; }
}
