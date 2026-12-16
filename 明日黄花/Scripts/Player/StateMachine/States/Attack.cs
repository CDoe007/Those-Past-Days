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
		var emits = ((IModifierContainerNode)Player).GetModifiers<Emit>();
		var bullets = ((IModifierContainerNode)Player).GetModifiers<BulletEmitInfo>();
		var emitInfo = new PlayerEmitInfo(GetTree().CurrentScene, Player);
		foreach (var mod in emits)
			foreach (var bullet in bullets)
				mod.OnEmit(bullet, emitInfo);
	}

	public override void Update(double delta)
	{
		base.Update(delta);
		TryFireAndThrowIfCanFire(PlayerTrigger.AttackExit);
	}
}
