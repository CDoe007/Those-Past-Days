namespace Core.AttributeSet;

public sealed class AttributeInfo<T> : IModifierContainerNode
{
    public T BaseValue;
    public T CurrentValue => Calculate(BaseValue);

    public ModifierContainerSet ModifierContainerSet { get; init; }

    public ModifierContainer ModifierContainer { get; init; }

    public AttributeInfo(T baseValue)
    {
        ModifierContainer = new();
        ModifierContainerSet = new(ModifierContainer);
        BaseValue = baseValue;
    }

    public T Calculate(in T value)
    {
        var calculates = ((IModifierContainerNode)this).GetModifiers<IModifierCalculate<T>>();
        var result = value;
        foreach (var calculate in calculates)
            result = calculate.OnCalculate(result);
        return result;
    }

    public void AddModifierCalculate(IModifierCalculate<T> modifierCalculate) => ModifierContainer.AddModifier(modifierCalculate);

    public bool RemoveModifierCalculate(IModifierCalculate<T> modifierCalculate) => ModifierContainer.RemoveModifier(modifierCalculate);

    public static explicit operator T(AttributeInfo<T> a) => a.CurrentValue;
}