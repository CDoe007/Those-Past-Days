namespace Core.ComponentModel;

public interface IComponentContainer
{
    public IEnumerable<IComponent> GetComponents();
    public IEnumerable<T> GetComponents<T>() where T : IComponent;
    public T GetComponent<T>() where T : IComponent;
    public bool HasComponent<T>() where T : IComponent;
}

public interface IComponentContainer<T> where T : IComponent
{
    public IEnumerable<T> GetComponents();
    public IEnumerable<T1> GetComponents<T1>() where T1 : T;
    public T1 GetComponent<T1>() where T1 : T;
    public bool HasComponent<T1>() where T1 : T;
}
