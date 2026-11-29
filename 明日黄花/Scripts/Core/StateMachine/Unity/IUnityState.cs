#if UNITY_2022_2_OR_NEWER

namespace Core.StateMachine.Unity
{
    public interface IUnityState<TState, TTrigger> : IState<TState, TTrigger> where TState : notnull where TTrigger : notnull
    {
        /// <summary>
        /// 每帧推进。名字故意不叫 Update：MonoBehaviour 上的 <c>Update()</c> 是被 Unity 当作消息调用的，
        /// 带参数的同名方法会被 Unity 报 “Update() can not take parameters”。
        /// </summary>
        void Tick(double delta);
    }
}
#endif