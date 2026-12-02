public partial class Ground : PlayerStateBase
{
    public override PlayerState State => PlayerState.Ground;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (!Body.IsOnFloor())
            TryFireAndThrowIfCanFire(PlayerTrigger.Fall);
        if (Input.IsActionJustPressed("Jump"))
            TryFireAndThrowIfCanFire(PlayerTrigger.Jump);
        Player.Speed = Player.Speed with { X = direction * Player.MoveSpeed };
    }

}
