namespace Core.ComponentModel.Modifier;

public class ModifierContainerSet(params List<IModifierContainer> modifierContainers) : IModifierContainer
{
    protected List<IModifierContainer> ModifierContainers = modifierContainers;

    public virtual void AddModifierContainer(IModifierContainer modifierContainer) => ModifierContainers.Add(modifierContainer);

    public virtual void RemoveModifierContainer(IModifierContainer modifierContainer) => ModifierContainers.Remove(modifierContainer);

    public virtual void ClearModifierContainer() => ModifierContainers.Clear();

    public virtual List<IModifierContainer> GetModifierContainers() => ModifierContainers;

    public IEnumerable<IComponent> GetComponents()
    {
        if (ModifierContainers.Count == 0)
            return Array.Empty<IComponent>();
        if (ModifierContainers.Count == 1)
            return ModifierContainers[0].GetComponents();

        return ModifierContainers.SelectMany(c => c.GetComponents());
    }

    public IEnumerable<T> GetComponents<T>() where T : class, IComponent
    {
        // 单容器是最常见的情况：直接透传下层集合，避免归并器的分配。
        if (ModifierContainers.Count == 0)
            return Array.Empty<T>();
        if (ModifierContainers.Count == 1)
            return ModifierContainers[0].GetComponents<T>();

        return Merge<T>();
    }

    // 多容器时按 ModifierComparer 做去重归并，保留原本的 Priority/Sequence 全局顺序。
    IEnumerable<T> Merge<T>() where T : class, IComponent
    {
        var pq = new PriorityQueue<(IModifier value, int source), IModifier>(ModifierComparer<IModifier>.Instance);
        var enumerators = new List<IEnumerator<T>>();
        try
        {
            foreach (var src in ModifierContainers)
            {
                ArgumentNullException.ThrowIfNull(src);
                var e = src.GetComponents<T>().GetEnumerator();
                enumerators.Add(e);
                if (e.MoveNext())
                    pq.Enqueue(((IModifier)e.Current, enumerators.Count - 1), (IModifier)e.Current);
            }
            bool hasLast = false;
            IModifier last = default!;
            while (pq.TryDequeue(out var item, out _))
            {
                var (value, srcIdx) = item;
                if (!hasLast || last != value)
                {
                    yield return (T)value;
                    last = value;
                    hasLast = true;
                }

                var e = enumerators[srcIdx];
                if (e.MoveNext())
                    pq.Enqueue(((IModifier)e.Current, srcIdx), (IModifier)e.Current);
            }
        }
        finally
        {
            foreach (var e in enumerators)
                e.Dispose();
        }
    }

    public bool HasComponent<T>() where T : IComponent
    {
        foreach (var container in ModifierContainers)
            if (container.HasComponent<T>())
                return true;

        return false;
    }

    public IEnumerable<T> GetModifiers<T>() where T : class, IModifier
    {
        var modifiers = GetComponents<T>();

        // 没有规则时直接把内部集合同一实例返回，省掉 ToArray() 的拷贝分配。
        if (!HasComponent<IModifierRule<T>>())
            return modifiers;

        IEnumerable<T> result = modifiers.ToArray();
        foreach (var rule in GetModifiers<IModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this);
        return result;
    }
}
