public partial class Idle : Ground
{
    public override PlayerState State => PlayerState.Idle;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (!Mathf.IsZeroApprox(Player.Speed.X))
            TryFireAndThrowIfCanFire(PlayerTrigger.Run);
    }


}
