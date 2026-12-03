using Core.ComponentModel.Modifier;

public interface IBullet : IModifier
{
	PackedScene BulletPrefab { get; }
}