/// <summary>
/// 命中派发词条：子弹碰到受击盒时把命中转交给 <see cref="IHitSender"/> 结算。
/// 同桶内的执行顺序由 <see cref="IModifier.Priority"/> 决定，通常通过 <see cref="BulletHitConfig"/> 配置。
/// </summary>
public record BulletHit(uint Sequence) : IBulletCollisionResponse
{
    public int Priority => -100;
    public void OnCollisionEntered(IBullet bullet, Node self, Node node)
    {
        if (self is not BulletHitbox hitbox || node is not Hurtbox hurtbox)
            return;

        if (!GodotObject.IsInstanceValid(hurtbox))
            return;

        hitbox.HitSender.OnHitSend(hurtbox.HitReceiver);
    }
}
