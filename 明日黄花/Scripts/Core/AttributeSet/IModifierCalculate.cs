using Core.ComponentModel.Modifier;

namespace Core.AttributeSet;

public interface IModifierCalculate<T> : IModifier
{
    public T OnCalculate(T value);
}