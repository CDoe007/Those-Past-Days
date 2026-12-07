public record BulletHit(uint Sequence) : IBulletCollisionResponse
{
    public void OnCollisionEntered(IBullet bullet, Node self, Node node)
    {
        if (self is BulletHitbox hitbox && node is HurtBox hurtBox)
        {
            hitbox.HitSender.OnHitSend(hurtBox.HitReceiver);
        }
    }
}