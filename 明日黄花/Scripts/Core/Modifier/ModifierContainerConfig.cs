namespace Core.ComponentModel.Modifier;

[GlobalClass]
public partial class ModifierContainerConfig : Resource
{
	readonly Lazy<ModifierContainer> ModifierContainer;
	[Export] ModifierConfigBase[]? configs;

	public ModifierContainerConfig()
	{
		ModifierContainer = new Lazy<ModifierContainer>(InitModifierContainer);
	}

	ModifierConfigBase[] Configs => configs!;

	public ModifierContainer InitModifierContainer()
	{
		ModifierContainer container = new();
		foreach (var config in Configs)
			container.AddModifier(config.GetModifier(), config.ModifierType);
		return container;
	}

	public ModifierContainer GetModifierContainer()
	{
		return ModifierContainer.Value;
	}

	public static explicit operator ModifierContainer(ModifierContainerConfig m)
	{
		return m.GetModifierContainer();
	}
}