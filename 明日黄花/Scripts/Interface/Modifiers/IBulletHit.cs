/// <summary>
/// 子弹命中结算词条：在伤害落地前改写 <see cref="DamageInfo"/>，并回答弹体是否继续飞行。
/// 与 <see cref="IBulletCollisionResponse"/> 的分工：本接口算「打成什么结果」，碰撞响应管「弹体怎么动」。
/// </summary>
public interface IBulletHit : IModifier
{
    /// <returns>true 表示弹体继续飞行；false 表示本目标之后停止飞行。</returns>
    bool OnHit(IBullet bullet, Node target, ref DamageInfo damage);
}
