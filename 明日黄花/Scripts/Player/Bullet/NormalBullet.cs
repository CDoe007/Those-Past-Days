using Core.ComponentModel.Modifier;

public partial class NormalBullet : RigidBody2D, IModifierContainerNode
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
		Area.BodyEntered += OnBodyEntered;
		Area.AreaEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
	}

	public void OnBodyEntered(Node node)
	{
	}
}
