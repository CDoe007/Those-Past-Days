using Core.ComponentModel.Modifier;

public partial class NormalBullet : RigidBody2D, IModifierContainerNode, IBullet
{
	#region Exports

	[Export] ModifierContainerConfig? modConfigs;

	#endregion


	#region Nodes

	Area2D? area;

	#endregion

	#region 其他Ready初始化参数

	#endregion

	#region 运行时参数



	#endregion

	#region 对外输出参数

	public Area2D Area => area!;

	public ModifierContainer ModifierContainer { get; init; }

	public ModifierContainerSet ModifierContainerSet { get; init; }

	#endregion

	public NormalBullet()
	{
		ModifierContainer = new();
		ModifierContainerSet = new(ModifierContainer);
	}

	public override void _Ready()
	{
		modConfigs!.AddRangeTo(ModifierContainer);
		area = GetNode<Area2D>("Area2D");
		Area.BodyEntered += OnCollisionEntered;
		Area.AreaEntered += OnCollisionEntered;
		BodyEntered += OnCollisionEntered;
		Area.BodyExited += OnCollisionEntered;
		Area.AreaExited += OnCollisionEntered;
		BodyExited += OnCollisionEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		IEnumerable<Node> collisions = [.. Area.GetOverlappingBodies(), .. Area.GetOverlappingBodies(), .. GetCollidingBodies()];
		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var collision in collisions)
			foreach (var response in responses)
				response.OnCollisionUpdate(collision, delta);
	}

	public void OnCollisionEntered(Node node)
	{
		var responses = ((IModifierContainer)this).GetModifiers<IBulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionEntered(node);
	}

	public void OnCollisionExited(Node node)
	{
		var responses = ((IModifierContainer)this).GetComponents<IBulletCollisionResponse>();
		foreach (var response in responses)
			response.OnCollisionExited(node);
	}
}
