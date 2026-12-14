namespace Core.Modifier;

public interface IModifierContainer
{
    public IEnumerable<Modifier> GetComponents();
    public IEnumerable<T> GetComponents<T>() where T : Modifier;
    public bool HasComponent<T>() where T : Modifier;
    public IEnumerable<T> GetModifiers<T>() where T : Modifier
    {
        var modifiers = GetComponents<T>();
        if (!HasComponent<ModifierRule<T>>())
            return modifiers;
        IEnumerable<T> result = modifiers.ToArray();
        foreach (var rule in GetModifiers<ModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this);
        return result.ToArray();
    }
}