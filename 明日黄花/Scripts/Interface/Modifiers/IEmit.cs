using Core.ComponentModel.Modifier;

public interface IEmit : IModifier
{
	void OnEmit(IBulletEmitInfo bulletEmitInfo, EmitInfo emitInfo);
}