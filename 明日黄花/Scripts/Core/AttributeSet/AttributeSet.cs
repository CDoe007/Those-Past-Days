using Core.ComponentModel.Modifier;

namespace Core.AttributeSet;

public class AttributeSet : Dictionary<string, AttributeSet.IAttributeInfo>
{
    public ModifierContainerSet ModifierContainerSet { get; } = new();

    public AttributeInfo<T> AddValue<T>(string name, T value) where T : notnull
    {
        var attributeInfo = new AttributeInfo<T>(value, ModifierContainerSet);
        Add(name, attributeInfo);
        return attributeInfo;
    }

    public interface IAttributeInfo;

    public sealed class AttributeInfo<T> : ModifierContainer, IAttributeInfo
    {
        public T BaseValue;
        public T CurrentValue => Calculate(BaseValue);

        ModifierContainerSet modifierContainerSet;

        public AttributeInfo(T baseValue, IModifierContainer _modifierContainer)
        {
            modifierContainerSet = new([this, _modifierContainer]);
            BaseValue = baseValue;
        }

        public T Calculate(T value) => ((IModifierContainer)modifierContainerSet).GetModifiers<IModifierCalculate<T>>().Aggregate(value, (v, m) => m.OnCalculate(v));

        public void AddModifierCalculate(IModifierCalculate<T> modifierCalculate) => AddModifier(modifierCalculate);

        public bool RemoveModifierCalculate(IModifierCalculate<T> modifierCalculate) => RemoveModifier(modifierCalculate);
    }
}