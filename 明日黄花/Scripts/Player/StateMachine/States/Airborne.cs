public partial class Airborne : Normal
{
    public override PlayerState State => PlayerState.Airborne;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (Player.IsOnFloor())
            TryFireAndThrowIfCanFire(PlayerTrigger.Land);
        Player.Speed += Player.GetGravity() * (float)delta;
        Player.Speed = Player.Speed with { X = direction * Player.MoveSpeed };
    }
}