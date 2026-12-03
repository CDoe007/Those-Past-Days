public partial class Attack : PlayerStateBase
{
	public override PlayerState State => PlayerState.Attack;

	public override void Enter()
	{
		base.Enter();
		Emit();
	}

	void Emit()
	{
		var emits = Mods.GetModifiers<IEmit>();
		var bullets = Mods.GetModifiers<IBulletEmitInfo>();
		foreach (var mod in emits)
			foreach (var bullet in bullets)
				mod.OnEmit(bullet, GetTree().Root);
	}

	public override void Update(double delta)
	{
		base.Update(delta);
		TryFireAndThrowIfCanFire(PlayerTrigger.AttackExit);
	}
}