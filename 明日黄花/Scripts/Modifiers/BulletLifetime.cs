using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// 子弹发射后经过设定时间自动消失。
/// </summary>
public record BulletLifetime(uint Sequence, float LifetimeSeconds) : IBulletInit
{
	public void OnInit(IBullet bullet)
	{
		var token = CancellationTokenSource.Token;
		if (bullet is Node node)
			_ = DespawnAfterDelayAsync(node, token);
	}

	public CancellationTokenSource CancellationTokenSource = new();

	public void ExitContainer()
	{
		CancellationTokenSource.Cancel();
	}

	async Task DespawnAfterDelayAsync(Node node, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		var tree = node.GetTree();
		if (tree is null)
			return;

		await tree.ToSignal(tree.CreateTimer(LifetimeSeconds, processAlways: false), SceneTreeTimer.SignalName.Timeout);

		cancellationToken.ThrowIfCancellationRequested();

		if (GodotObject.IsInstanceValid(node))
			node.QueueFree();
	}
}
