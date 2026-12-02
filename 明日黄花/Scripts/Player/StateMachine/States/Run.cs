public partial class Run : Ground
{
    public override PlayerState State => PlayerState.Run;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (Mathf.IsZeroApprox(Player.Speed.X))
            TryFireAndThrowIfCanFire(PlayerTrigger.Stop);
    }

}
