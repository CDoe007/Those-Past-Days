using System.Diagnostics.CodeAnalysis;

namespace Core.AttributeSet;

public class AttributeSet : Dictionary<Type, object>, IModifierContainerNode
{
    public ModifierContainer ModifierContainer { get; init; }

    public ModifierContainerSet ModifierContainerSet { get; init; }

    public AttributeSet()
    {
        ModifierContainer = new ModifierContainer();
        ModifierContainerSet = new ModifierContainerSet(ModifierContainer);
    }


    public AttributeInfo<T> AddValue<T>(T value)
    {
        var attributeInfo = new AttributeInfo<T>(value);
        ((IModifierContainerNode)attributeInfo).AddChild(this);
        Add(typeof(T), attributeInfo);
        return attributeInfo;
    }

    public AttributeInfo<T> GetValue<T>() => (AttributeInfo<T>)this[typeof(T)];

    public bool TryGetValue<T>([MaybeNullWhen(false)] out AttributeInfo<T> info)
    {
        if (TryGetValue(typeof(T), out var boxed) && boxed is AttributeInfo<T> typed)
        {
            info = typed;
            return true;
        }

        info = null;
        return false;
    }

    public AttributeInfo<T> GetOrAddValue<T>(T value)
        => TryGetValue<T>(out var info) ? info : AddValue(value);

    public AttributeInfo<T> SetValue<T>(T value)
    {
        var info = GetOrAddValue(value);
        info.BaseValue = value;
        return info;
    }

    public bool Contains<T>() => ContainsKey(typeof(T));
}