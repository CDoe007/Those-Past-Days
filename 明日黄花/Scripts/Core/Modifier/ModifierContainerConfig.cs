namespace Core.ComponentModel.Modifier;

[GlobalClass]
public partial class ModifierContainerConfig : Resource
{
	[Export] ModifierConfigBase[]? configs;

	ModifierConfigBase[] Configs => configs!;

	public void AddRangeTo(ModifierContainer container)
	{
		foreach (var config in Configs)
			config.AddTo(container);
	}
}