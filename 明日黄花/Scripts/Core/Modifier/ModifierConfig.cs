namespace Core.ComponentModel.Modifier;

public abstract partial class ModifierConfig<T> : ModifierConfigBase where T : class, IModifier
{
	public override Type ModifierType => typeof(T);

	readonly Lazy<T> Modifier;

	public ModifierConfig()
	{
		Modifier = new (ModifierInit);
	}

	protected abstract T ModifierInit();

	public override T GetModifier()
	{
		return Modifier.Value;
	}

	public override void AddTo(ModifierContainer container)
	{
		container.AddModifier(GetModifier());
	}
	
	public static explicit operator T(ModifierConfig<T> m) => m.GetModifier();
}