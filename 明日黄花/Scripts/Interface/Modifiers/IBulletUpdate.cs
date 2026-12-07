public interface IBulletUpdate : IModifier
{
    void OnUpdate(IBullet bullet, double delta);
}