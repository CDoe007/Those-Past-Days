[GlobalClass]
public partial class NormalBulletEmitInfoConfig : ModifierConfig<BulletEmitInfo>
{
	[Export] PackedScene? bulletPrefab;
	[Export] float speed;
	protected override BulletEmitInfo CreateModifier()
	{
		return new NormalBulletEmitInfo(bulletPrefab!, speed);
	}
}