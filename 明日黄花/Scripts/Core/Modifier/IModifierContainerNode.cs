namespace Core.Modifier;

public interface IModifierContainerNode : IModifierContainer
{
    ModifierContainer ModifierContainer { get; }
    ModifierContainerSet ModifierContainerSet { get; }

    IEnumerable<T> IModifierContainer.GetModifiers<T>()
    {
        return ((IModifierContainer)ModifierContainerSet).GetModifiers<T>();
    }

    IEnumerable<T> IModifierContainer.GetModifiers<T>(object? context)
    {
        return ((IModifierContainer)ModifierContainerSet).GetModifiers<T>(context);
    }

    IEnumerable<Modifier> IModifierContainer.GetComponents()
    {
        return ModifierContainerSet.GetComponents();
    }

    IEnumerable<T> IModifierContainer.GetComponents<T>()
    {
        return ModifierContainerSet.GetComponents<T>();
    }

    bool IModifierContainer.HasComponent<T>()
    {
        return ModifierContainerSet.HasComponent<T>();
    }

    void AddChild(IModifierContainerNode modifierContainerNode)
    {
        ModifierContainerSet.AddModifierContainer(modifierContainerNode.ModifierContainerSet);
    }

    void RemoveChild(IModifierContainerNode modifierContainerNode)
    {
        ModifierContainerSet.RemoveModifierContainer(modifierContainerNode.ModifierContainerSet);
    }

    static IModifierContainer[] GetInheritedContainers(IModifierContainerNode source)
    {
        var containers = source.ModifierContainerSet.GetModifierContainers();
        var inherited = new List<IModifierContainer>(containers.Count);
        foreach (var container in containers)
        {
            if (ReferenceEquals(container, source.ModifierContainer))
                continue;

            inherited.Add(container);
        }

        return inherited.ToArray();
    }
}
