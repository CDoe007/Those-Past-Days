namespace Core.ComponentModel.Modifier;

public interface IModifier : IComponent, IComparer<IModifier>, IComparable<IModifier>
{
    public int Priority => 0;

    public string DisplayName => GetType().Name;

    public string Description => string.Empty;

    public uint? Sequence { get; protected set; }

    public virtual bool IsActive => Sequence is { };

    public virtual void Active()
    {
        Sequence = ModifierSequenceManager.GetSequence();
        OnActive();
    }

    public virtual void OnActive()
    { }

    public virtual void Inactive()
    {
        OnInactive();
        Sequence = null;
    }

    public virtual void OnInactive()
    { }

}
