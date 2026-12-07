/// <summary>
/// 玩家的受击盒：按组件类型把伤害 / 击退分派给同级的管理器节点。
/// </summary>
[GlobalClass]
public partial class PlayerHurtBox : HurtBox
{
    Player? player;
    public Player Player => player!;
    public virtual void Setup(Player _player)
    {
        base.Setup(_player, _player);
        player = _player;
    }
}
