using Core.AttributeSet;

/// <summary>
/// 击退叠加取最高规则：多个 <see cref="KnockbackAdd"/> 同时存在时，
/// 只让当前 <see cref="KnockbackAdd.AddSpeed"/> 模长最大的一份参与
/// <see cref="KnockbackVelocity"/> 的计算；其余实例仍保留在容器里正常衰减。
/// </summary>
public class KnockbackAddHighestOnlyRule : ModifierRule<ModifierCalculate<KnockbackVelocity>>
{
    public override string DisplayName => "击退叠加取最高";

    public override string Description => "多个击退叠加同时生效时，只采用当前击退速度最高的一份。";

    public override IEnumerable<ModifierCalculate<KnockbackVelocity>> GetRelatedModifiers(
        IEnumerable<ModifierCalculate<KnockbackVelocity>> modifiers,
        IModifierContainer container)
    {
        KnockbackAdd? strongest = null;
        var strongestSquared = 0f;

        foreach (var modifier in modifiers)
        {
            if (modifier is not KnockbackAdd add)
                continue;

            var speedSquared = add.AddSpeed.LengthSquared();
            if (!float.IsFinite(speedSquared) || (strongest is not null && speedSquared <= strongestSquared))
                continue;

            strongest = add;
            strongestSquared = speedSquared;
        }

        foreach (var modifier in modifiers)
        {
            if (modifier is KnockbackAdd add && !ReferenceEquals(add, strongest))
                continue;

            yield return modifier;
        }
    }
}
