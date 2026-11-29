namespace Core.StateMachine;

public interface IState<TState, TTrigger> where TState : notnull where TTrigger : notnull
{
    void Enter(Stateless.StateMachine<TState, TTrigger>.Transition transition);
    void Enter();
    void Exit(Stateless.StateMachine<TState, TTrigger>.Transition transition);
    void Exit();
}