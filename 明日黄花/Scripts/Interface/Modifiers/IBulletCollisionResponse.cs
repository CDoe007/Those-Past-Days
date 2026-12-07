public interface IBulletCollisionResponse : IModifier
{
    void OnCollisionEntered(IBullet bullet, Node self, Node node)
    { }
    void OnCollisionExited(IBullet bullet, Node self, Node node)
    { }
    void OnCollisionUpdate(IBullet bullet, Node self, Node node, double delta)
    { }
}
