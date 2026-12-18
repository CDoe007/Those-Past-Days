/// <summary>
/// 子弹碰撞响应的规则查询上下文，标识本次碰撞的子弹、碰撞发起节点与对方节点。
/// 例如 <see cref="BulletHitbox"/> 命中受击盒时传入，供 <see cref="ModifierRule{T}"/> 区分受击盒命中与墙体碰撞。
/// </summary>
public readonly record struct BulletCollisionContext(IBullet Bullet, Node Self, Node Target)
{
    public bool IsHurtboxHit => Self is BulletHitbox && Target is Hurtbox;
}
