public record PlayerEmitInfo(Node Parent, Player Player) : EmitInfo(Parent)
{
    public override Vector2 Position => Player.GlobalPosition;

    public override Vector2 Direction => (int)Player.Facing * Vector2.Right;

    public override float Speed => Player.Attributes.GetValue<BulletSpeed>().CurrentValue.Value;

    public override IModifierContainer[] InheritedContainers { get; } = [Player.ModifierContainerSet];
}
