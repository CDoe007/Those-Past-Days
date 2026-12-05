using System.Threading.Tasks;
using Core.ComponentModel.Modifier;

/// <summary>
/// 子弹发射后经过设定时间自动消失。
/// </summary>
public class BulletLifetime(float lifetimeSeconds) : IBulletInit
{
	public uint? Sequence { get; set; }

	public float LifetimeSeconds => lifetimeSeconds;

	public void OnInit(IBullet bullet)
	{
		if (bullet is Node node)
			_ = DespawnAfterDelayAsync(node);
	}

	async Task DespawnAfterDelayAsync(Node node)
	{
		var tree = node.GetTree();
		if (tree is null)
			return;

		// 用场景树计时器代替 Task.Delay，跟随场景暂停与时间缩放。
		await tree.ToSignal(tree.CreateTimer(lifetimeSeconds, processAlways: false), SceneTreeTimer.SignalName.Timeout);

		// 子弹可能已经撞墙销毁，计时结束后先确认实例仍然有效。
		if (GodotObject.IsInstanceValid(node))
			node.QueueFree();
	}
}
