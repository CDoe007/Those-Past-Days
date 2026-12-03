using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class NormalBulletConfig : ModifierConfig<IBullet>
{
	[Export] PackedScene? bulletPrefab;
	protected override IBullet ModifierInit()
	{
		return new NormalBullet(bulletPrefab!);
	}
}