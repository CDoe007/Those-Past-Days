namespace Core.Modifier;

public abstract class ModifierRule<T> : Modifier where T : Modifier
{
    public abstract IEnumerable<T> GetRelatedModifiers(IEnumerable<T> modifiers, IModifierContainer container);
}
