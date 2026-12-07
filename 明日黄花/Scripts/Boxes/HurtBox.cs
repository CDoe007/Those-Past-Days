/// <summary>
/// 受击盒：只负责接收命中并把结果交回发送方，具体扣血 / 击退由子类分派给管理器。
/// </summary>
[GlobalClass]
public partial class HurtBox : Area2D
{
    IHitReceiver? hitReceiver;
    IModifierContainer? container;
    public IHitReceiver HitReceiver => hitReceiver!;
    public IModifierContainer Container => container!;
    public virtual void Setup(IHitReceiver _hitReceiver, IModifierContainer _container)
    {
        hitReceiver = _hitReceiver;
        container = _container;
    }
}
