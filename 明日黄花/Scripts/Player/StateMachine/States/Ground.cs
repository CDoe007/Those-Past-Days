public partial class Ground : PlayerStateBase
{
    public override PlayerState State => PlayerState.Ground;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (!Body.IsOnFloor())
        {
            TryFireAndThrowIfCanFire(PlayerTrigger.Fall);
        }
    }

}
