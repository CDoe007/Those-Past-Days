public abstract class BulletEmitInfo(PackedScene bulletPrefab, float speed) : Modifier
{
	public PackedScene BulletPrefab { get; init; } = bulletPrefab;

	public float Speed { get; init; } = speed;
}