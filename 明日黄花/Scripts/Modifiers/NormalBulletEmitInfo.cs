public record NormalBulletEmitInfo(PackedScene BulletPrefab) : IBulletEmitInfo
{
	public uint? Sequence { get; set; }
}