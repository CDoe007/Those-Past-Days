namespace Core.AttributeSet;

/// <summary>
/// 属性计算词条基类：挂在 <see cref="AttributeInfo{T}"/> 的容器上，按 Priority / Sequence 顺序改写当前值。
/// </summary>
public abstract class ModifierCalculate<T> : Modifier.Modifier
{
    public abstract T OnCalculate(T value);
}
