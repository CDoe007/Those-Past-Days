namespace Core.Modifier;

public abstract class ModifierRule<T> : Modifier where T : Modifier
{
    public abstract IEnumerable<T> GetRelatedModifiers(IEnumerable<T> modifiers, IModifierContainer container);

    /// <summary>
    /// 查询时可选的调用方上下文（例如本次碰撞的双方）；不关心上下文的规则沿用两参数重载即可。
    /// </summary>
    public virtual IEnumerable<T> GetRelatedModifiers(IEnumerable<T> modifiers, IModifierContainer container, object? context)
        => GetRelatedModifiers(modifiers, container);
}
