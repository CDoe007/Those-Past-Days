public record NormalBullet(PackedScene BulletPrefab) : IBullet
{
	public uint? Sequence { get; set; }
}