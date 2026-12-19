/// <summary>
/// 场景内存活敌人的注册表，供追踪、收束等词条做零分配的最近目标查询。
/// 敌人由 <see cref="EnemyBase"/> 在入树时注册、离树时注销；查询只读取已注册的节点。
/// </summary>
public static class EnemyRegistry
{
    static readonly List<Node2D> Enemies = new();

    /// <summary>当前已注册敌人的只读视图；可能包含待清理节点，使用前请校验有效性。</summary>
    public static IReadOnlyList<Node2D> All => Enemies;

    public static void Register(Node2D enemy)
    {
        ArgumentNullException.ThrowIfNull(enemy);

        if (!Enemies.Contains(enemy))
            Enemies.Add(enemy);
    }

    public static void Unregister(Node2D? enemy)
    {
        if (enemy is not null)
            Enemies.Remove(enemy);
    }

    /// <summary>
    /// 返回距离 <paramref name="position"/> 最近且未超出 <paramref name="maxDistance"/> 的有效敌人。
    /// 已释放、已入队销毁或已死亡的敌人会被跳过，不会成为追踪目标。
    /// </summary>
    public static bool TryGetNearest(Vector2 position, float maxDistance, out Node2D? nearest)
    {
        nearest = null;

        if (float.IsNaN(maxDistance) || maxDistance < 0f)
            return false;

        var bestDistanceSquared = maxDistance * maxDistance;
        foreach (var enemy in Enemies)
        {
            if (!GodotObject.IsInstanceValid(enemy) || enemy.IsQueuedForDeletion())
                continue;

            if (enemy is EnemyBase { IsDead: true })
                continue;

            var distanceSquared = position.DistanceSquaredTo(enemy.GlobalPosition);
            if (distanceSquared > bestDistanceSquared)
                continue;

            bestDistanceSquared = distanceSquared;
            nearest = enemy;
        }

        return nearest is not null;
    }

    /// <summary>
    /// 查询距离指定坐标最近的敌人的世界坐标；没有有效目标时返回 false。
    /// </summary>
    public static bool TryGetNearestPosition(Vector2 position, float maxDistance, out Vector2 nearestPosition)
    {
        if (TryGetNearest(position, maxDistance, out var enemy) && enemy is not null)
        {
            nearestPosition = enemy.GlobalPosition;
            return true;
        }

        nearestPosition = default;
        return false;
    }

    /// <summary>把指定半径内的有效敌人收集到调用方复用的缓冲区，避免逐帧分配集合。</summary>
    public static void CollectInRadius(Vector2 position, float radius, List<Node2D> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        buffer.Clear();

        if (float.IsNaN(radius) || radius < 0f)
            return;

        var radiusSquared = radius * radius;
        foreach (var enemy in Enemies)
        {
            if (!GodotObject.IsInstanceValid(enemy) || enemy.IsQueuedForDeletion())
                continue;

            if (enemy is EnemyBase { IsDead: true })
                continue;

            if (position.DistanceSquaredTo(enemy.GlobalPosition) <= radiusSquared)
                buffer.Add(enemy);
        }
    }
}
