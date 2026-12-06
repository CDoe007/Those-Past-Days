namespace Core.ComponentModel.Modifier;

public interface IModifier : IComponent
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
