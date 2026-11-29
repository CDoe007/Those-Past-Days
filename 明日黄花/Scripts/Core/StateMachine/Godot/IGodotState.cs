namespace Core.StateMachine.Godot;

public interface IGodotState<TState, TTrigger> : IState<TState, TTrigger> where TState : notnull where TTrigger : notnull
{
    public void Update(double delta);
}