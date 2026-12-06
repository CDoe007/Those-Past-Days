using Core.ComponentModel.Modifier;

namespace Core.AttributeSet;

public class AttributeSet : Dictionary<string, object>, IModifierContainerNode
{
    public ModifierContainer ModifierContainer { get; init; }

    public ModifierContainerSet ModifierContainerSet { get; init; }

    public AttributeSet()
    {
        ModifierContainer = new ModifierContainer();
        ModifierContainerSet = new ModifierContainerSet(ModifierContainer);
    }


    public AttributeInfo<T> AddValue<T>(string name, T value) where T : notnull
    {
        var attributeInfo = new AttributeInfo<T>(value, ModifierContainerSet);
        Add(name, attributeInfo);
        return attributeInfo;
    }
}