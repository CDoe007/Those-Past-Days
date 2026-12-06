using System.Threading;

namespace Core.ComponentModel.Modifier;

public static class ModifierSequenceManager
{
    static readonly Lock _lock = new();
    static uint CurrentSequence = 1;
    public static uint GetSequence()
    {
        lock (_lock)
            return CurrentSequence++;
    }
}