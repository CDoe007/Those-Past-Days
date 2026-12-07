public record BulletHit(uint Sequence) : IBulletCollisionResponse
{
    public void OnCollisionEntered(IBullet bullet, Node self, Node node)
    {
        if (self is not BulletHitbox hitbox || node is not HurtBox hurtBox)
            return;

        if (hurtBox.HitReceiver is not { } receiver || receiver is not Node receiverNode || !GodotObject.IsInstanceValid(receiverNode))
            return;

        hitbox.HitSender.OnHitSend(receiver);
    }
}
