public partial class Jump : Airborne
{
    public override PlayerState State => PlayerState.Jump;

    public override void Enter()
    {
        Player.Speed = new Vector2(Player.Speed.X, -Player.JumpVelocity);
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        if (Player.Speed.Y > 0.0f)
            TryFireAndThrowIfCanFire(PlayerTrigger.Fall);
    }
}
