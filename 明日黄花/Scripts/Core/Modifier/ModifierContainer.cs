namespace Core.Modifier;

public class ModifierContainer : IModifierContainer, IDisposable
{
    // 键是加入时使用的静态类型 T，值一定是 SortedSet<T>：
    // 元素类型与键严格一致，查询时可以直接把内部集合当作 IEnumerable<T> 返回，不再 Cast<T>()。
    protected readonly Dictionary<Type, object> Modifiers = new();

    readonly SortedSet<Modifier> components = new(ModifierComparer<Modifier>.Instance);

    public int Count => components.Count;

    public void AddModifier<T>(T modifier) where T : Modifier
    {
        if (modifier.Sequence == 0)
            throw new ArgumentOutOfRangeException(nameof(modifier), modifier.DisplayName, "Sequence不能为0");
        if (!components.Add(modifier))
            return;

        SortedSet<T> set;
        if (Modifiers.TryGetValue(typeof(T), out var boxed))
            set = (SortedSet<T>)boxed;
        else
        {
            set = new SortedSet<T>(ModifierComparer<T>.Instance);
            Modifiers.Add(typeof(T), set);
        }

        modifier.EnterContainer(this);
        set.Add(modifier);
    }

    public bool RemoveModifier<T>(T modifier) where T : Modifier
    {
        if (!Modifiers.TryGetValue(typeof(T), out var boxed))
            return false;

        var set = (SortedSet<T>)boxed;
        if (!set.Remove(modifier))
            return false;

        components.Remove(modifier);
        if (set.Count == 0)
            Modifiers.Remove(typeof(T));

        modifier.ExitContainer(this);
        return true;
    }

    public void ClearModifiers()
    {
        // 词条的 ExitContainer 可能顺手摘除自己挂上的子词条，先快照再遍历。
        foreach (var modifier in components.ToArray())
            modifier.ExitContainer(this);

        Modifiers.Clear();
        components.Clear();
    }

    /// <summary>
    /// 释放容器内的全部词条，逐个触发 <see cref="Modifier.ExitContainer"/>。
    /// 由宿主在自身销毁时显式调用（对应 <see cref="Godot.GodotObject.NotificationPredelete"/>），重复调用无副作用。
    /// </summary>
    public void Dispose()
    {
        ClearModifiers();
    }

    public IEnumerable<Modifier> GetComponents() => components;

    public bool ContainsModifier(Modifier modifier) => components.Contains(modifier);

    // 零分配查询：命中时直接返回内部有序集合（隐式转换为 IEnumerable<T>，不复制、不装箱）；
    // 未命中返回静态空数组。返回的是内部集合的视图，调用方不要反向修改它。
    public IEnumerable<T> GetComponents<T>() where T : Modifier
        => Modifiers.TryGetValue(typeof(T), out var set) && set is IEnumerable<T> typed
            ? typed
            : Array.Empty<T>();

    public bool HasComponent<T>() where T : Modifier => Modifiers.ContainsKey(typeof(T));
}
