using Leopotam.EcsProto;

namespace GBB.Scripting
{
    public abstract class ADM_DataValue_CacheableGlobal<TValueType> : ADM_DataValueTyped<TValueType>
    {
        public ADM_DataValue_CacheableGlobal(
            DataValueType dataValueType,
            ADM_DataValueTyped<ProtoEntity> entityChain) : base(
                dataValueType,
                entityChain) 
        {
            
        }

        private static readonly D_CachedValue<TValueType> cachedValue = new();

        public sealed override TValueType Value_Get(
            in ProtoEntity entity)
        {
            //Возвращаем кэшированное значение
            return cachedValue.Value_Get(this);
        }

        protected internal abstract TValueType Value_Get_Internal();
    }
}
