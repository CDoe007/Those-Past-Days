/// <summary>
/// 命中派发词条的配置：把 <see cref="BulletHitResponse"/> 注入 <see cref="BulletCollisionResponse"/> 桶。
/// 优先级由词条自身写死（-100，小者先），保证先结算伤害再分裂 / 销毁。
/// </summary>
[GlobalClass]
public partial class BulletHitResponseConfig : ModifierConfig<BulletCollisionResponse>
{

    protected override BulletCollisionResponse CreateModifier()
        => new BulletHitResponse();
}
