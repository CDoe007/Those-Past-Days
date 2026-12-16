public abstract class BulletEmitInfo(PackedScene bulletPrefab, float speedScale) : Modifier
{
	public PackedScene BulletPrefab { get; init; } = bulletPrefab;

	/// <summary>弹种或预制体的基准弹速倍率，与玩家的 <see cref="BulletSpeed"/> 属性相乘。</summary>
	public float SpeedScale { get; init; } = speedScale;
}
