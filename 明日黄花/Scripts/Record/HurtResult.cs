/// <summary>
/// 受伤结算结果：是否生效、受伤前后的血量，以及由此推导的实际伤害与致命判定。
/// </summary>
public readonly record struct HurtResult(
    bool IsHurtApplied,
    IHurt? HurtInfo = null,
    double PreviousHealth = 0,
    double CurrentHealth = 0)
{
    public double AppliedHurt => Math.Max(0, PreviousHealth - CurrentHealth);

    public bool IsFatal => PreviousHealth > 0 && CurrentHealth <= 0;
}
