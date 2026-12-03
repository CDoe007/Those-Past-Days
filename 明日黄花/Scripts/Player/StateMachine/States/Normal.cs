public partial class Normal : PlayerStateBase
{
    public override PlayerState State => PlayerState.Normal;

    public override void Update(double delta)
    {
        base.Update(delta);
        if (!Mathf.IsZeroApprox(direction))
            Player.Facing = (Facings)Mathf.Sign(direction);
        if (Input.IsActionJustPressed("Attack"))
            TryFireAndThrowIfCanFire(PlayerTrigger.Attack);
    }

}
