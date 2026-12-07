/// <summary>
/// 子弹伤害属性维度。用独立类型分桶，避免和弹速、寿命等共用同一个 <c>AttributeInfo</c> 计算链。
/// </summary>
public readonly record struct Damage(float Value);

/// <summary>
/// 子弹击退属性维度，与 <see cref="Damage"/> 同理独占一个桶。
/// </summary>
public readonly record struct Knockback(float Value);
