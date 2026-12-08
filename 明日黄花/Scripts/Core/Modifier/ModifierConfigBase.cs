namespace Core.Modifier;

[GlobalClass]
public abstract partial class ModifierConfigBase : Resource
{
	public abstract void AddTo(ModifierContainer container);
}