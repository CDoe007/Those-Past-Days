namespace Core.ComponentModel.Modifier;

public interface IModifierRule<T> : IModifier where T : IModifier
{
    public abstract IEnumerable<T> GetRelatedModifiers(IEnumerable<T> modifiers, IModifierContainer container);
}
