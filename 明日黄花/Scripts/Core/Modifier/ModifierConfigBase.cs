namespace Core.ComponentModel.Modifier;

[GlobalClass]
public abstract partial class ModifierConfigBase : Resource
{
	public abstract Type ModifierType { get; }
	public abstract IModifier GetModifier();

	// 按配置自身的静态类型把修正器加入容器：ModifierConfig<T> 里以 T 调用泛型 AddModifier，
	// 这样存储集合的元素类型与键一致，运行期不需要反射构造 SortedSet。
	public abstract void AddTo(ModifierContainer container);
}