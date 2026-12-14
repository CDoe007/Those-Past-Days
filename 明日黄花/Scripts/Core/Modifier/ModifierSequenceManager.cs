using System.Threading;

namespace Core.Modifier;

public static class ModifierSequenceManager
{
    static readonly Lock _lock = new();
    static uint CurrentSequence = 0;
    public static uint GetSequence()
    {
        lock (_lock)
            return ++CurrentSequence;
    }
}