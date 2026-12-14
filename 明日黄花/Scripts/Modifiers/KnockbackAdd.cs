using Core.AttributeSet;

/// <summary>
/// 速度叠加词条（B）：依赖注入一个 <see cref="KnockbackImpulse"/>（A），
/// <see cref="OnCalculate"/> 把 A 的当前速度加到 <see cref="KnockbackVelocity"/> 上。
/// 每次击退挂一个实例，容器里多个实例按顺序叠加；衰减由 A 的 <see cref="KnockbackImpulse.GetSpeed"/> 动态计算。
/// </summary>
public class KnockbackAdd(KnockbackImpulse impulse) : ModifierCalculate<KnockbackVelocity>
{
    public override string DisplayName => "击退叠加";

    public override KnockbackVelocity OnCalculate(KnockbackVelocity value) => new(value.Value + impulse.GetSpeed());
}
