
using System.Collections.Generic;

using Leopotam.EcsProto;

using GBB.Scripting;

namespace GBB.Map
{
    public sealed class ScriptModule_Map : AScriptModule
    {
        #region List
        protected override ref string[] ListEntityCodes
        {
            get
            {
                return ref listEntityCodes;
            }
        }
        string[] listEntityCodes =
        {
            listEntityProvince
        };

        const string listEntityProvince = "province";

        protected override void ListType_Init(
            string listPrefixCode, string listEntityCode)
        {
            //Инициализируем тип соответственно коду
            if (listEntityCode == listEntityProvince)
            {
                ListType_InitPrefix<C_ProvinceCore>(listPrefixCode);
            }
            else
            {
                base.ListType_Init(
                    listPrefixCode, listEntityCode);
            }
        }

        protected override bool DataGetter_List_GetObjectByEntity(
            string listPrefixCode, string listEntityCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<List<ProtoEntity>> list)
        {
            //Возвращаем сущность списка соответственно коду
            if (listEntityCode == listEntityProvince)
            {
                return DataGetter_List_GetObjectByPrefix<C_ProvinceCore>(
                    listPrefixCode, previousDG,
                    out list);
            }
            else
            {
                return base.DataGetter_List_GetObjectByEntity(
                    listPrefixCode, listEntityCode, previousDG,
                    out list);
            }
        }
        #endregion
    }
}
