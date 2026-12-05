using Core.ComponentModel.Modifier;

public interface IBulletEmitInfo : IModifier
{
	PackedScene BulletPrefab { get; }

	float Speed { get; }
}