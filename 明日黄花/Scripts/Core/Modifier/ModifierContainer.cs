namespace Core.ComponentModel.Modifier;

public class ModifierContainer : IModifierContainer
{
    protected Dictionary<Type, SortedSet<IModifier>> Modifiers = new();

    readonly SortedSet<IModifier> components = new(ModifierComparer<IModifier>.Instance);

    public int Count => components.Count;

    public void AddModifier<T>(T modifier) where T : IModifier => AddModifier(modifier, typeof(T));

    public void AddModifier(IModifier modifier, Type type)
    {
        if (modifier.IsActive())
        {
            GD.PrintErr($"{modifier.DisplayName} is Active");
            return;
        }
        if (!components.Add(modifier))
            return;

        SortedSet<IModifier> set;

        if (!Modifiers.ContainsKey(type))
        {
            set = new SortedSet<IModifier>(ModifierComparer<IModifier>.Instance);
            Modifiers.Add(type, set);
        }
        else set = Modifiers[type];

        modifier.Active();
        set.Add(modifier);
    }

    public bool RemoveModifier<T>(T modifier) where T : IModifier
    {
        return RemoveModifier(modifier, typeof(T));
    }

    public bool RemoveModifier(IModifier modifier, Type type)
    {
        if (!Modifiers.TryGetValue(type, out var set) || !set.Remove(modifier))
            return false;

        components.Remove(modifier);
        if (set.Count == 0)
            Modifiers.Remove(type);

        modifier.Inactive();
        return true;
    }

    public void ClearModifiers()
    {
        foreach (var modifier in components)
            modifier.Inactive();

        Modifiers.Clear();
        components.Clear();
    }

    public IEnumerable<IComponent> GetComponents() => components;

    public bool ContainsModifier(IModifier modifier) => components.Contains(modifier);

    public IEnumerable<T> GetComponents<T>() where T : IComponent => Modifiers.TryGetValue(typeof(T), out var modifiers) ? modifiers.Cast<T>() : [];

    public bool HasComponent<T>() where T : IComponent => Modifiers.ContainsKey(typeof(T));
}
