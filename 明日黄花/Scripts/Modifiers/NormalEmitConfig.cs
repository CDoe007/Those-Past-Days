[GlobalClass]
public partial class NormalEmitConfig : ModifierConfig<Emit>
{
	protected override Emit CreateModifier()
	{
		return new NormalEmit();
	}
}