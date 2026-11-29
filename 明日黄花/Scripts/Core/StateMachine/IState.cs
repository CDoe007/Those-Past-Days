namespace Core.StateMachine;

public interface IState<TState, TTrigger> where TState : notnull where TTrigger : notnull
{
    void Enter(TState Source, TTrigger Trigger, TState Destination);
    void Enter();
    void Exit(TState Source, TTrigger Trigger, TState Destination);
    void Exit();
}