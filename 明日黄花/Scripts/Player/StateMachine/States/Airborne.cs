public partial class Airborne : PlayerStateBase
{
    public override PlayerState State => PlayerState.Airborne;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (Body.IsOnFloor())
            TryFireAndThrowIfCanFire(PlayerTrigger.Land);
        Player.Speed += Body.GetGravity() * (float)delta;
        Player.Speed = Player.Speed with { X = direction * Player.MoveSpeed };
    }
}
