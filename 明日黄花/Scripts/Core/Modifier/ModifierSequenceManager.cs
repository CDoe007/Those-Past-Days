namespace Core.ComponentModel.Modifier;

public static class ModifierSequenceManager
{
    static uint CurrentSequence;
    public static uint GetSequence() => CurrentSequence++;
}