using Core.ComponentModel.Modifier;

[GlobalClass]
public partial class NormalEmitConfig : ModifierConfig<IEmit>
{
	protected override IEmit ModifierInit()
	{
		return new NormalEmit();
	}
}