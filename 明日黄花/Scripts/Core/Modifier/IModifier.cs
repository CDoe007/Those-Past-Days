namespace Core.Modifier;

public interface IModifier
{
    int Priority => 0;

    string DisplayName => GetType().Name;

    string Description => string.Empty;

    uint Sequence { get; init; }

    void EnterContainer()
    {
    }

    virtual void ExitContainer()
    {
    }
}
