using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Core.ExtensionCanceledException;

namespace Core.StateMachine;

public partial class StateMachine<TState, TTrigger> : Node where TState : notnull where TTrigger : notnull
{

    public enum UpdateMode
    {
        Idle,
        Physics,
        Manual,
    }

    /// <summary>
    /// 驱动方式。默认 <see cref="UpdateMode.Manual"/>：由拥有者调用 <see cref="Update(double)"/>。
    /// 若改成 Idle/Physics，就必须停止手动 Tick，否则状态每帧会更新两次。
    /// </summary>
    [Export] protected UpdateMode updateMode = UpdateMode.Manual;

    public override void _Process(double delta)
    {
        if (updateMode == UpdateMode.Idle)
            Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (updateMode == UpdateMode.Physics)
            Update(delta);
    }

    /// <summary>
    /// 由叶子状态依次向上调用每一层父状态（superstate）的 Update，
    /// 这样 Idle/Run 这类空壳叶子可以复用 Ground/Airborne 里的公共逻辑。
    /// 本帧内一旦发生状态切换就停止，避免用旧状态继续跑上层逻辑。
    /// </summary>
    public void Update(double delta)
    {
        try
        {
            Factory[stateMachine.State].Update(delta);
        }
        catch (StateFireCanceledException<TState, TTrigger>)
        { }
    }

    protected Stateless.StateMachine<TState, TTrigger> stateMachine => _stateMachine!;

    Stateless.StateMachine<TState, TTrigger>? _stateMachine;
    public StateFactory Factory => factory!;

    StateFactory? factory;

    public virtual void Setup(TState defaultState)
    {
        _stateMachine = new(defaultState);
        factory = new(this);
#if DEBUG
        _stateMachine.OnTransitioned(t => GD.Print($"from {t.Source} to {t.Destination} by {t.Trigger}"));
#endif
    }

    public TState CurrentState => stateMachine!.State;

    public void SetSubstateOf(TState superState, TState substate)
    {
        stateMachine.Configure(substate).SubstateOf(superState);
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

    public class StateFactory(StateMachine<TState, TTrigger> stateMachine) : IDictionary<TState, IState<TState, TTrigger>>
    {
        public Dictionary<TState, IState<TState, TTrigger>> StateDictionary { get; } = new();

        protected Stateless.StateMachine<TState, TTrigger> StateMachine => stateMachine.stateMachine;

        public ICollection<TState> Keys => StateDictionary.Keys;

        public ICollection<IState<TState, TTrigger>> Values => StateDictionary.Values;

        public int Count => StateDictionary.Count;

        public bool IsReadOnly => false;

        public IState<TState, TTrigger> this[TState key]
        {
            get => StateDictionary[key];
            set
            {
                if (ContainsKey(key))
                    StateDictionary[key] = value;
                else Add(key, value);
            }
        }


        public void Clear()
        {
            StateDictionary.Clear();
        }

        public void Add(TState key, IState<TState, TTrigger> value)
        {
            StateDictionary.Add(key, value);
            var config = StateMachine.Configure(key).OnEntry(() => this[key].Enter()).OnEntry(t => this[key].Enter(new Transition(t))).OnExit(() => this[key].Exit()).OnExit(t => this[key].Exit(new Transition(t)));
        }

        public bool ContainsKey(TState key) => StateDictionary.ContainsKey(key);

        public bool Remove(TState key) => StateDictionary.Remove(key);

        public bool TryGetValue(TState key, [MaybeNullWhen(false)] out IState<TState, TTrigger> value) => StateDictionary.TryGetValue(key, out value);

        public void Add(KeyValuePair<TState, IState<TState, TTrigger>> item) => Add(item.Key, item.Value);

        public bool Contains(KeyValuePair<TState, IState<TState, TTrigger>> item) => StateDictionary.Contains(item);

        public void CopyTo(KeyValuePair<TState, IState<TState, TTrigger>>[] array, int arrayIndex) => ((IDictionary<TState, IState<TState, TTrigger>>)StateDictionary).CopyTo(array, arrayIndex);

        public bool Remove(KeyValuePair<TState, IState<TState, TTrigger>> item) => ((IDictionary<TState, IState<TState, TTrigger>>)StateDictionary).Remove(item);

        public IEnumerator<KeyValuePair<TState, IState<TState, TTrigger>>> GetEnumerator() => StateDictionary.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public record Transition(Stateless.StateMachine<TState, TTrigger>.Transition t)
    {
        public TState Source => t.Source;
        public TTrigger Trigger => t.Trigger;
        public TState Destination => t.Destination;
    }
}
