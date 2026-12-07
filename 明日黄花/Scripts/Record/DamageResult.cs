/// <summary>
/// 一次伤害的处理结果：伤害是否实际生效、原始伤害、以及受伤结算结果。
/// </summary>
public readonly record struct DamageResult(
    bool IsDamageApplied,
    IDamage? DamageInfo,
    HurtResult? HurtResult) : IHitResult;
