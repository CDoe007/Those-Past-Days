/// <summary>
/// 一次伤害的处理结果：是否受理、原始伤害、以及受伤结算结果。
/// </summary>
public readonly record struct DamageResult(
    bool IsDamageApplied,
    IDamage? DamageInfo,
    HurtResult? HurtResult) : IHitResult;
