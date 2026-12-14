namespace Core.Modifier;

public class ModifierComparer<T> : IComparer<T> where T : Modifier
{
    public static readonly ModifierComparer<T> Instance = new();

    public static int CompareModifiers(T? x, T? y)
    {

        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        if (x.Sequence == 0)
            throw new ArgumentOutOfRangeException(nameof(x), x.DisplayName, "Sequence不能为0");
        if (y.Sequence == 0)
            throw new ArgumentOutOfRangeException(nameof(y), y.DisplayName, "Sequence不能为0");

        if (x.Sequence == y.Sequence)
            return 0;
        var priority = x.Priority.CompareTo(y.Priority);
        if (priority != 0)
            return priority;
        return x.Sequence.CompareTo(y.Sequence);
    }

    public int Compare(T? x, T? y) => CompareModifiers(x, y);
}
