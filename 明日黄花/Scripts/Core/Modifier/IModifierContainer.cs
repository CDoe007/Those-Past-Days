namespace Core.Modifier;

public interface IModifierContainer
{
    public IEnumerable<IModifier> GetComponents();
    public IEnumerable<T> GetComponents<T>() where T : IModifier;
    public bool HasComponent<T>() where T : IModifier;
    public IEnumerable<T> GetModifiers<T>() where T : IModifier
    {
        var modifiers = GetComponents<T>();
        if (!HasComponent<IModifierRule<T>>())
            return modifiers;
        IEnumerable<T> result = modifiers.ToArray();
        foreach (var rule in GetModifiers<IModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this);
        return result.ToArray();
    }
}