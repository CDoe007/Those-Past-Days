using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class BulletLifetimeConfig : ModifierConfig<IBulletUpdate>
{
	[Export] float lifetimeSeconds = 5f;

	protected override IBulletUpdate ModifierInit()
	{
		return new BulletLifetime(lifetimeSeconds);
	}
}
