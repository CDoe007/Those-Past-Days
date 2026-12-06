namespace Core.ComponentModel.Modifier;

public interface IModifierContainer : IComponentContainer
{
    public IEnumerable<T> GetModifiers<T>() where T : IModifier
    {
        var modifiers = GetComponents<T>();
        if (!HasComponent<IModifierRule<T>>())
            return modifiers;
        IEnumerable<T> result = modifiers;
        foreach (var rule in GetModifiers<IModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this);
        return result;
    }
}