using Leopotam.EcsProto;

using System;

namespace GBB.Scripting
{
    public abstract class ADM_DataValueTyped<TValueType> : ADM_DataValue
    {
        public ADM_DataValueTyped(
            DataValueType dataValueType,
            ADM_DataValueTyped<ProtoEntity> entityChain) : base(dataValueType)
        {
            this.entityChain = entityChain;
        }

        readonly ADM_DataValueTyped<ProtoEntity> entityChain;

        public TValueType Value_GetChained(in ProtoEntity entity)
        {
            //Если цепь не пуста, возвращаем значение для сущности из цепи
            if (entityChain != null)
            {
                return Value_GetInternalChained(entityChain.Value_GetChained(in entity));
            }
            //Иначе сразу возвращаем значение
            else
            {
                return Value_GetInternalChained(in entity);
            }
        }

        protected abstract TValueType Value_GetInternalChained(in ProtoEntity entity);
        
        [Obsolete]
        public virtual TValueType Value_Get(in ProtoEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
