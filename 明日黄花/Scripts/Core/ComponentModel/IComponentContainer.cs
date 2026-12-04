namespace Core.ComponentModel;

public interface IComponentContainer
{
    public IEnumerable<IComponent> GetComponents();
    public IEnumerable<T> GetComponents<T>() where T : class, IComponent;
    public bool HasComponent<T>() where T : IComponent;
}
