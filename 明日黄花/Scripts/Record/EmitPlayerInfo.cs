public record PlayerEmitInfo(Node Parent, Player Player) : EmitInfo(Parent)
{
    public override Vector2 Position => Player.GlobalPosition;

    public override Vector2 Speed => Player.Attributes.GetValue<BulletSpeed>().CurrentValue.Value * (int)Player.Facing * Vector2.Right;

    public override IModifierContainer[] InheritedContainers { get; } = [Player.ModifierContainerSet];
}
