namespace Core.Modifier;

public interface IModifierContainer
{
    public IEnumerable<Modifier> GetComponents();
    public IEnumerable<T> GetComponents<T>() where T : Modifier;
    public bool HasComponent<T>() where T : Modifier;

    public IEnumerable<T> GetModifiers<T>() where T : Modifier => GetModifiers<T>(null);

    /// <summary>
    /// 与 <see cref="GetModifiers{T}()"/> 相同，但把本次查询的上下文原样传给同桶规则。
    /// 上下文由调用方定义，核心只负责传递，不解释其类型。
    /// </summary>
    public IEnumerable<T> GetModifiers<T>(object? context) where T : Modifier
    {
        var modifiers = GetComponents<T>();
        if (!HasComponent<ModifierRule<T>>())
            return modifiers;
        IEnumerable<T> result = modifiers;
        foreach (var rule in GetModifiers<ModifierRule<T>>())
            result = rule.GetRelatedModifiers(result, this, context);
        return result;
    }
}
