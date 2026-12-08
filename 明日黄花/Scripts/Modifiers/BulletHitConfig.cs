/// <summary>
/// 命中派发词条的配置：把 <see cref="BulletHit"/> 注入 <see cref="IBulletCollisionResponse"/> 桶，
/// 并用 <see cref="priority"/> 调整它相对分裂、销毁等其它碰撞响应的执行顺序（小者先）。
/// </summary>
[GlobalClass]
public partial class BulletHitConfig : ModifierConfig<IBulletCollisionResponse>
{

    protected override IBulletCollisionResponse CreateModifier()
        => new BulletHit(ModifierSequenceManager.GetSequence());
}
