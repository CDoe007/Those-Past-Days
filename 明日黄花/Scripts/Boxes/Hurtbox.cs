/// <summary>
/// 受击盒：把自身的 <see cref="IHitReceiver"/> 暴露给命中发送方，
/// 具体解析与分派由宿主（<see cref="Player"/> / <see cref="EnemyBase"/>）完成。
/// </summary>
[GlobalClass]
public partial class Hurtbox : Area2D
{
    IHitReceiver? hitReceiver;
    IModifierContainer? container;
    public IHitReceiver HitReceiver => hitReceiver!;
    public IModifierContainer Container => container!;
    public virtual void Setup(IHitReceiver _hitReceiver, IModifierContainer? _container = null)
    {
        hitReceiver = _hitReceiver;
        container = _container;
    }
}
