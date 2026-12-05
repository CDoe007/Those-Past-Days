public record NormalBulletEmitInfo(PackedScene BulletPrefab, float Speed) : IBulletEmitInfo
{
	public uint? Sequence { get; set; }
}