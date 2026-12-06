using Core.AttributeSet;

namespace Core.ComponentModel.Modifier;

public sealed class AttributeInfo<T> : ModifierContainer
{
    public T BaseValue;
    public T CurrentValue => Calculate(BaseValue);

    public ModifierContainerSet ModifierContainerSet { get; init; }

    public AttributeInfo(T baseValue, IModifierContainer _modifierContainer)
    {
        ModifierContainerSet = new(this, _modifierContainer);
        BaseValue = baseValue;
    }

    public T Calculate(in T value)
    {
        var calculates = ModifierContainerSet.GetModifiers<IModifierCalculate<T>>();
        var result = value;
        foreach (var calculate in calculates)
            result = calculate.OnCalculate(result);
        return result;
    }

    public void AddModifierCalculate(IModifierCalculate<T> modifierCalculate) => AddModifier(modifierCalculate);

    public bool RemoveModifierCalculate(IModifierCalculate<T> modifierCalculate) => RemoveModifier(modifierCalculate);

    public static explicit operator T(AttributeInfo<T> a) => a.CurrentValue;
}