using System.Diagnostics.CodeAnalysis;
using Godot;

namespace Core.StateMachine;

public partial class StateMachine<TState, TTrigger> where TState : notnull where TTrigger : notnull
{

    protected Stateless.StateMachine<TState, TTrigger> stateMachine { get; set; }

    public StateFactory Factory { get; protected set; }

    public StateMachine(TState defaultState)
    {
        stateMachine = new(defaultState);
        Factory = new(this);
    }

    public TState CurrentState => stateMachine.State;

    public void SetSubstateOf(TState state, TState substate)
    {
        stateMachine.Configure(state).SubstateOf(substate);
    }

    public void SetFactory(StateFactory factory)
    {
        Factory = factory;
    }

    public void SetOnEntryFrom(TState state, TTrigger trigger, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).OnEntryFrom(trigger, action);
    }

    public void SetOnEntry(TState state, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).OnEntry(action);
    }

    public void SetOnEntry(TState state, Action action)
    {
        stateMachine.Configure(state).OnEntry(action);
    }

    public void SetOnExit(TState state, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).OnExit(action);
    }

    public void SetOnExit(TState state, Action action)
    {
        stateMachine.Configure(state).OnExit(action);
    }

    public void SetOnActivate(TState state, Action action)
    {
        stateMachine.Configure(state).OnActivate(action);
    }

    public void SetOnDeactivate(TState state, Action action)
    {
        stateMachine.Configure(state).OnDeactivate(action);
    }

    public void SetPermit(TState state, TTrigger trigger, TState targetState, Func<bool>? condition = null)
    {
        var config = stateMachine.Configure(state);
        if (condition != null)
            config.PermitIf(trigger, targetState, condition);
        else
            config.Permit(trigger, targetState);
    }

    public void SetPermitDynamic(TState state, TTrigger trigger, Func<TState> targetStateFunc, Func<bool>? condition = null)
    {
        var config = stateMachine.Configure(state);
        if (condition != null)
            config.PermitDynamicIf(trigger, targetStateFunc, condition);
        else
            config.PermitDynamic(trigger, targetStateFunc);
    }

    public void SetPermitReentry(TState state, TTrigger trigger, Func<bool>? condition = null)
    {
        var config = stateMachine.Configure(state);
        if (condition != null)
            config.PermitReentryIf(trigger, condition);
        else
            config.PermitReentry(trigger);
    }

    public void SetInitialTransition(TState state, TState substate)
    {
        stateMachine.Configure(state).InitialTransition(substate);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, Action action)
    {
        stateMachine.Configure(state).InternalTransition(trigger, action);
    }

    public void SetInternalTransition(TState state, TTrigger trigger, Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.Configure(state).InternalTransition(trigger, action);
    }

    public void SetTransitioned(Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.OnTransitioned(action);
    }

    public void SetTransition(Action<Stateless.StateMachine<TState, TTrigger>.Transition> action)
    {
        stateMachine.OnTransitionCompleted(action);
    }

    public bool CanFire(TTrigger trigger)
    {
        return stateMachine.CanFire(trigger);
    }

    public bool TryFire(TTrigger trigger)
    {
        if (!CanFire(trigger))
            return false;
        Fire(trigger);
        return true;
    }

    public void Fire(TTrigger trigger)
    {
        stateMachine.Fire(trigger);
    }

    public bool IsInState(TState state)
    {
        return stateMachine.IsInState(state);
    }

    public void Activate()
    {
        stateMachine.Activate();
    }

    public void Deactivate()
    {
        stateMachine.Deactivate();
    }

    public void ToDotGraph()
    {
        string graph = Stateless.Graph.UmlDotGraph.Format(stateMachine.GetInfo());
        string path = "res://";
        using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        if (file != null)
            file.StoreString(graph);
    }

    public class StateFactory(StateMachine<TState, TTrigger> stateMachine)
    {
        protected Stateless.StateMachine<TState, TTrigger> StateMachine => stateMachine.stateMachine;

        public Dictionary<TState, IState<TState, TTrigger>> StateDictionary { get; } = new();

        public IState<TState, TTrigger> this[TState stateType]
        {
            get => GetState(stateType);
            set => SetState(stateType, value);
        }

        public virtual void AddState(TState stateType, IState<TState, TTrigger> state)
        {
            if (StateDictionary.TryAdd(stateType, state))
            {
                var config = StateMachine.Configure(stateType)
                .OnEntry(() => this[stateType].Enter())
                .OnEntry(transition => this[stateType].Enter(transition))
                .OnExit(() => this[stateType].Exit())
                .OnExit(transition => this[stateType].Exit(transition));
            }
        }

        public void SetState(TState stateType, IState<TState, TTrigger> state)
        {
            if (StateDictionary.ContainsKey(stateType))
                StateDictionary[stateType] = state;
            else
                AddState(stateType, state);
        }

        public IState<TState, TTrigger> GetState(TState stateType)
        {
            if (!StateDictionary.TryGetValue(stateType, out var state))
                throw new KeyNotFoundException($"State {stateType} not found.");
            return state;
        }

        public bool TryGetState(TState stateType, [MaybeNullWhen(false)] out IState<TState, TTrigger> state)
        {
            return StateDictionary.TryGetValue(stateType, out state);
        }

        public void Clear()
        {
            StateDictionary.Clear();
        }

        public bool RemoveState(TState stateType)
        {
            return StateDictionary.Remove(stateType);
        }
    }
}
