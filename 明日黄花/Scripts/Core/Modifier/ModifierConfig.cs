namespace Core.Modifier;

public abstract partial class ModifierConfig<T> : ModifierConfigBase where T : class, IModifier
{
	protected abstract T CreateModifier();

	public override void AddTo(ModifierContainer container)
	{
		container.AddModifier(CreateModifier());
	}

	public static explicit operator T(ModifierConfig<T> m) => m.CreateModifier();
}