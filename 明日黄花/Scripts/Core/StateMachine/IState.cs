namespace Core.StateMachine;

public interface IState<TState, TTrigger> where TState : notnull where TTrigger : notnull
{
    void Enter(StateMachine<TState, TTrigger>.Transition transition) => Enter();
    void Enter()
    { }
    void Exit(StateMachine<TState, TTrigger>.Transition transition) => Exit();
    void Exit()
    { }
    void Update(double delta);
}