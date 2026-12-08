using Core.AttributeSet;

/// <summary>
/// 速度叠加词条（B）：依赖注入一个 <see cref="KnockbackImpulse"/>（A），
/// <see cref="OnCalculate"/> 把 A 的当前速度加到 <see cref="KnockbackVelocity"/> 上。
/// 每次击退挂一个实例，容器里多个实例按顺序叠加；衰减由 A 的 <see cref="KnockbackImpulse.GetSpeed"/> 动态计算。
/// </summary>
public record KnockbackAdd(uint Sequence, KnockbackImpulse Impulse) : IModifierCalculate<KnockbackVelocity>
{
    public string DisplayName => "击退叠加";

    public KnockbackVelocity OnCalculate(KnockbackVelocity value) => new(value.Value + Impulse.GetSpeed());
}
