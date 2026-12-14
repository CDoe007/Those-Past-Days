public abstract class BulletCollisionResponse : Modifier
{
    public virtual void OnCollisionEntered(IBullet bullet, Node self, Node node)
    { }
    public virtual void OnCollisionExited(IBullet bullet, Node self, Node node)
    { }
    public virtual void OnCollisionUpdate(IBullet bullet, Node self, Node node, double delta)
    { }
}
