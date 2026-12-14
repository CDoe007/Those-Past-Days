using Core.AttributeSet;

/// <summary>
/// 速度叠加词条：把当前帧的击退速度加到 <see cref="KnockbackVelocity"/> 上。
/// 由 <see cref="KnockbackUpdate"/> 在进入容器时创建、离开容器时移除，不直接配置到场景。
/// 每次击退挂一个实例，容器里多个实例按顺序叠加。
/// </summary>
public class KnockbackAdd : ModifierCalculate<KnockbackVelocity>
{
    public override string DisplayName => "击退叠加";

    public Vector2 AddSpeed = Vector2.Zero;

    public override KnockbackVelocity OnCalculate(KnockbackVelocity value) => new(value.Value + AddSpeed);
}
