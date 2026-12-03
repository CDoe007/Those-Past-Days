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
		var mods = Mods.GetModifiers<IEmit>();
		foreach (var mod in mods)
		{
			mod.OnEmit();
		}
	}
}