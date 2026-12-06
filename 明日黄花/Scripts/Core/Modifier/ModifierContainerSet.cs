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

    public IEnumerable<T> GetComponents<T>() where T : IComponent
    {
        // 单容器是最常见的情况：直接透传下层集合，避免归并器的分配。
        if (ModifierContainers.Count == 0)
            return Array.Empty<T>();
        if (ModifierContainers.Count == 1)
            return ModifierContainers[0].GetComponents<T>();

        // 双容器是最常见的有子容器的情况：先按类型短路，只有两侧都命中才真正归并。
        if (ModifierContainers.Count == 2)
        {
            var first = ModifierContainers[0];
            var second = ModifierContainers[1];
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);

            var firstHas = first.HasComponent<T>();
            var secondHas = second.HasComponent<T>();
            if (!firstHas)
                return secondHas ? second.GetComponents<T>() : Array.Empty<T>();
            if (!secondHas)
                return first.GetComponents<T>();

            return MergeTwo<T>(first, second);
        }

        return MergeMany<T>();
    }

    // 两个有序集合的双路归并：顺序与去重规则与 MergeMany 一致，但不建堆、不建枚举器列表。
    static IEnumerable<T> MergeTwo<T>(IModifierContainer first, IModifierContainer second) where T : IComponent
    {
        using var firstEnumerator = first.GetComponents<T>().GetEnumerator();
        using var secondEnumerator = second.GetComponents<T>().GetEnumerator();

        var hasFirst = firstEnumerator.MoveNext();
        var hasSecond = secondEnumerator.MoveNext();
        var hasLast = false;
        var lastSequence = 0u;

        while (hasFirst || hasSecond)
        {
            bool takeFirst;
            if (!hasSecond)
                takeFirst = true;
            else if (!hasFirst)
                takeFirst = false;
            else
                takeFirst = ModifierComparer<IModifier>.CompareModifiers(
                    (IModifier)firstEnumerator.Current, (IModifier)secondEnumerator.Current) <= 0;

            T current;
            if (takeFirst)
            {
                current = firstEnumerator.Current;
                hasFirst = firstEnumerator.MoveNext();
            }
            else
            {
                current = secondEnumerator.Current;
                hasSecond = secondEnumerator.MoveNext();
            }

            var sequence = ((IModifier)current).Sequence;
            if (hasLast && sequence == lastSequence)
                continue; // 与 MergeMany 相同：同一 Sequence 只产出一次

            lastSequence = sequence;
            hasLast = true;
            yield return current;
        }
    }

    // 多容器时按 ModifierComparer 做去重归并，保留原本的 Priority/Sequence 全局顺序。
    IEnumerable<T> MergeMany<T>() where T : IComponent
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
                if (!hasLast || last.Sequence != value.Sequence)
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

    public IEnumerable<T> GetModifiers<T>() where T : IModifier
    {
        var modifiers = GetComponents<T>();

        if (!HasComponent<IModifierRule<T>>())
            return modifiers;

        IEnumerable<T> result = modifiers.ToArray();
        foreach (var rule in GetModifiers<IModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this);
        return result;
    }
}
