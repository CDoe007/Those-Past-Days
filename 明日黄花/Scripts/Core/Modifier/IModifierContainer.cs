namespace Core.ComponentModel.Modifier;

public interface IModifierContainer : IComponentContainer
{
    public IEnumerable<T> GetModifiers<T>() where T : class, IModifier
    {
        var modifiers = GetComponents<T>();

        // 没有规则时直接把内部集合同一实例返回，省掉 ToArray() 的拷贝分配。
        if (!HasComponent<IModifierRule<T>>())
            return modifiers;

        IEnumerable<T> result = modifiers.ToArray();
        foreach (var rule in GetModifiers<IModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this);
        return result;
    }
}