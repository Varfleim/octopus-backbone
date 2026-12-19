
using System.Collections.Generic;

using Leopotam.EcsProto;

using GBB.Scripting;

namespace GBB.Core
{
    internal sealed class DM_List_All<TEntityType> : ADM_DataValue_CacheableGlobal<List<ProtoEntity>>
        where TEntityType : struct
    {
        private static ProtoIt entities_I;

        public static void Init(
            ProtoIt cEntities_I)
        {
            entities_I = cEntities_I;
        }

        public DM_List_All(
            ADM_DataValueTyped<ProtoEntity> entityChain) : base(
                DataValueType.Scope,
                entityChain)
        {

        }

        protected override List<ProtoEntity> Value_Get_Internal()
        {
            //Рассчитываем значение
            List<ProtoEntity> entities = new(entities_I.LenSlow());
            foreach(ProtoEntity entity in entities_I)
            {
                entities.Add(entity);
            }

            return entities;
        }

        protected override List<ProtoEntity> Value_GetInternalChained(in ProtoEntity entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
