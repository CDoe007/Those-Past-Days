[GlobalClass]
public partial class NormalEmitConfig : ModifierConfig<Emit>
{
	[Export] float spreadAngleDegrees = 60f;

	public override Emit CreateModifier()
	{
		return new NormalEmit(spreadAngleDegrees);
	}
}
