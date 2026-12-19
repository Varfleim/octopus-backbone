using System;
using System.Collections.Concurrent;

using Leopotam.EcsProto;

namespace GBB.Scripting
{
    public abstract class ADM_DataValue_CacheableEntity<TValueType> : ADM_DataValueTyped<TValueType>
    {
        public ADM_DataValue_CacheableEntity(
            DataValueType dataValueType,
            ADM_DataValueTyped<ProtoEntity> entityChain) : base(
                dataValueType,
                entityChain)
        {

        }

        private static readonly ConcurrentDictionary<ProtoEntity, D_CachedValue<TValueType>> cachedValues = new();

        [Obsolete]
        public sealed override TValueType Value_Get(
            in ProtoEntity entity)
        {
            //Получаем или создаём контейнер для переданной сущности
            D_CachedValue<TValueType> cachedValue = cachedValues.GetOrAdd(
                entity, 
                new D_CachedValue<TValueType>());

            //Возвращаем кэшированное значение
            return cachedValue.Value_Get(
                this, 
                in entity);
        }

        protected internal abstract TValueType Value_Get_Internal(in ProtoEntity entity);
    }
}
