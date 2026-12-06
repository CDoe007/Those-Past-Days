namespace Core.ComponentModel.Modifier;

public interface IModifier : IComponent
{
    public int Priority => 0;

    public string DisplayName => GetType().Name;

    public string Description => string.Empty;

    public uint Sequence { get; init; }

    public virtual void EnterContainer()
    {
    }

    public virtual void ExitContainer()
    {
    }
}
