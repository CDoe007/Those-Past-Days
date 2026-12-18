[GlobalClass]
public partial class BulletHitbox : Hitbox
{
    IBullet? bullet;
    public IBullet Bullet => bullet!;

    public virtual void Setup(IBullet _bullet, IModifierContainer _container)
    {
        bullet = _bullet;
        base.Setup(_bullet, _container);
    }

    public override void OnCollisionEntered(Node node)
    {
        if (Bullet.IsDespawning)
            return;
        var responses = Container.GetModifiers<BulletCollisionResponse>(new BulletCollisionContext(Bullet, this, node));
        foreach (var response in responses)
            response.OnCollisionEntered(Bullet, this, node);
    }

    public override void OnCollisionExited(Node node)
    {
        if (Bullet.IsDespawning)
            return;

        var responses = Container.GetModifiers<BulletCollisionResponse>(new BulletCollisionContext(Bullet, this, node));
        foreach (var response in responses)
            response.OnCollisionExited(Bullet, this, node);
    }
}
