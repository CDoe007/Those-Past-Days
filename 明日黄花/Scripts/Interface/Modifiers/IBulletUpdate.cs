using Core.ComponentModel.Modifier;

public interface IBulletUpdate : IModifier
{
    void OnUpdate(IBullet bullet, double delta);
}