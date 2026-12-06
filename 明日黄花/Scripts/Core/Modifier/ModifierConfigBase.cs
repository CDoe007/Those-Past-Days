namespace Core.ComponentModel.Modifier;

[GlobalClass]
public abstract partial class ModifierConfigBase : Resource
{
	public abstract Type ModifierType { get; }

	public abstract void AddTo(ModifierContainer container);
}