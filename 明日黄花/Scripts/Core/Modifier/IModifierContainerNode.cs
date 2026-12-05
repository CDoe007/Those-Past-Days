namespace Core.ComponentModel.Modifier;

public interface IModifierContainerNode : IModifierContainer
{
    ModifierContainer ModifierContainer { get; }
    ModifierContainerSet ModifierContainerSet { get; }

    IEnumerable<T> IModifierContainer.GetModifiers<T>()
    {
        return ((IModifierContainer)ModifierContainerSet).GetModifiers<T>();
    }

    IEnumerable<IComponent> IComponentContainer.GetComponents()
    {
        return ModifierContainerSet.GetComponents();
    }

    IEnumerable<T> IComponentContainer.GetComponents<T>()
    {
        return ModifierContainerSet.GetComponents<T>();
    }

    bool IComponentContainer.HasComponent<T>()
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
}