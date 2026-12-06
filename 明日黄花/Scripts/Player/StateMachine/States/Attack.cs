using Core.ComponentModel.Modifier;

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
		var emits = ((IModifierContainerNode)Player).GetModifiers<IEmit>();
		var bullets = ((IModifierContainerNode)Player).GetModifiers<IBulletEmitInfo>();
		foreach (var mod in emits)
			foreach (var bullet in bullets)
				mod.OnEmit(bullet, new PlayerEmitInfo(GetTree().CurrentScene, Player));
	}

	public override void Update(double delta)
	{
		base.Update(delta);
		TryFireAndThrowIfCanFire(PlayerTrigger.AttackExit);
	}
}