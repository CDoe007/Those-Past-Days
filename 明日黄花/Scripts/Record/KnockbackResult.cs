using Core.ComponentModel;

/// <summary>
/// 击退处理结果：命中组件里需要写回一个组件，因此实现 <see cref="IComponent"/>。
/// </summary>
public readonly record struct KnockbackResult(bool IsApplied) : IHitResult;
