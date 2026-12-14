namespace Core.Modifier;

public abstract class Modifier
{
    public virtual int Priority => 0;

    public virtual string DisplayName => GetType().Name;

    public virtual string Description => "";

    public uint Sequence { get; init; }

    protected Modifier()
    {
        Sequence = ModifierSequenceManager.GetSequence();
    }

    public virtual void EnterContainer(ModifierContainer modifierContainer)
    {
    }

    public virtual void ExitContainer(ModifierContainer modifierContainer)
    {
    }
}