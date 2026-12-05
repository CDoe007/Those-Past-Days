using Core.ComponentModel.Modifier;

public interface IBulletCollisionResponse : IModifier
{
    void OnCollisionEntered(IBullet bullet, Node node)
    { }
    void OnCollisionExited(IBullet bullet, Node node)
    { }
    void OnCollisionUpdate(IBullet bullet, Node node, double delta)
    { }
}
