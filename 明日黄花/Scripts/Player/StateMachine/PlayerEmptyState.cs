[GlobalClass]
public partial class PlayerEmptyState : PlayerStateBase
{
    public override PlayerState State => state;
    [Export] PlayerState state;
}