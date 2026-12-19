using Leopotam.EcsProto;

namespace GBB.Scripting
{
    public abstract class APlayerAction
    {
        public abstract void Execute(in ProtoEntity rootEntity);
    }
}
