namespace Core.ComponentModel.Modifier;

public class ModifierContainerSet(params List<IModifierContainer> modifierContainers) : IModifierContainer
{
    protected List<IModifierContainer> ModifierContainers = modifierContainers;

    public virtual void AddModifierContainer(IModifierContainer modifierContainer) => ModifierContainers.Add(modifierContainer);

    public virtual void RemoveModifierContainer(IModifierContainer modifierContainer) => ModifierContainers.Remove(modifierContainer);

    public virtual void ClearModifierContainer() => ModifierContainers.Clear();

    public virtual List<IModifierContainer> GetModifierContainers() => ModifierContainers;

    public IEnumerable<IComponent> GetComponents() => ModifierContainers.SelectMany(c => c.GetComponents());

    public IEnumerable<T> GetComponents<T>() where T : IComponent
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

    public bool HasComponent<T>() where T : IComponent => ModifierContainers.Any(m => m.HasComponent<T>());
}
