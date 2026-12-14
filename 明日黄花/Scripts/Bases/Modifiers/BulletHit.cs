/// <summary>
/// 子弹命中结算词条：在伤害落地前改写 <see cref="DamageInfo"/>。
/// 需要让弹体停止飞行 / 立即消失时，直接调用 <see cref="IBullet.Despawn"/>；
/// 不调用则本次命中后弹体继续飞行。
/// 与 <see cref="BulletCollisionResponse"/> 的分工：本接口算「打成什么结果」，碰撞响应管「弹体怎么动」。
/// </summary>
public abstract class BulletHit : Modifier
{
    public abstract void OnHit(IBullet bullet, Node target, ref DamageInfo damage);
}
