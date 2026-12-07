namespace Core.ComponentModel;

public class ComponentContainer : IComponentContainer
{
    protected readonly List<IComponent> components = new();

    public ComponentContainer()
    {
    }

    public ComponentContainer(IEnumerable<IComponent> source)
    {
        if (source is List<IComponent> sourceList)
        {
            components = sourceList;
        }
        else components = [.. source];
    }

    public void AddComponent(IComponent component)
    {
        if (components.Contains(component))
            return;

        components.Add(component);
    }

    public bool RemoveComponent(IComponent component) => components.Remove(component);

    public void ClearComponents() => components.Clear();

    public bool ContainsComponent(IComponent component) => components.Contains(component);

    public IEnumerable<IComponent> GetComponents() => components;

    public IEnumerable<T> GetComponents<T>() where T : IComponent => components.OfType<T>();

    public bool HasComponent<T>() where T : IComponent => components.Any(component => component is T);

    public T GetComponent<T>() where T : IComponent => (T)components.First(p => p is T);
}

public class ComponentContainer<T> : IComponentContainer<T> where T : IComponent
{
    protected readonly List<T> components = new();

    public ComponentContainer()
    {
    }

    public ComponentContainer(IEnumerable<T> source)
    {
        if (source is List<T> sourceList)
        {
            components = sourceList;
        }
        else components = [.. source];
    }

    public void AddComponent(T component)
    {
        if (components.Contains(component))
            return;

        components.Add(component);
    }

    public bool RemoveComponent(T component) => components.Remove(component);

    public void ClearComponents() => components.Clear();

    public bool ContainsComponent(T component) => components.Contains(component);

    public IEnumerable<T> GetComponents() => components;

    public IEnumerable<T1> GetComponents<T1>() where T1 : T => components.OfType<T1>();

    public bool HasComponent<T1>() where T1 : T => components.Any(component => component is T1);

    public T1 GetComponent<T1>() where T1 : T => (T1)components.First(p => p is T1);
}
