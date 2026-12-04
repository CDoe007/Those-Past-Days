namespace Core.ComponentModel.Modifier;

public class ModifierComparer<T> : IComparer<T> where T : IModifier
{
    public static ModifierComparer<T> Instance = new();

    public static int CompareModifiers(T? x, T? y)
    {

        if (x is null)
            return -1;
        if (y is null)
            return 1;

        if (x.Sequence == y.Sequence)
            return 0;
        var priority = x.Priority.CompareTo(y.Priority);
        if (priority != 0)
            return priority;
        if (x.Sequence is { } xSequence && y.Sequence is { } ySequence)
            return xSequence.CompareTo(ySequence);
        if (x.Sequence is null && y.Sequence is not null)
            return 1;
        if (x.Sequence is not null && y.Sequence is null)
            return -1;

        return 0;
    }

    public int Compare(T? x, T? y) => CompareModifiers(x, y);
}