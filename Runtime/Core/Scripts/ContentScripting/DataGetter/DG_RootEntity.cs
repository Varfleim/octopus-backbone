
using Leopotam.EcsProto;

using GBB.Scripting;

namespace GBB.Core
{
    internal sealed class DG_RootEntity : ADM_DataValueTyped<ProtoEntity>
    {
        public DG_RootEntity(
            ADM_DataValueTyped<ProtoEntity> entityChain) : base(
                DataValueType.Scope,
                entityChain) 
        {
            
        }

        protected override ProtoEntity Value_GetInternalChained(
            in ProtoEntity entity)
        {
            //Возвращаем саму переданную сущность
            return entity;
        }
    }
}
