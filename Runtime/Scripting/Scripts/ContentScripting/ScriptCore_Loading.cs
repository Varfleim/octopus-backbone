using System.Collections.Generic;

namespace GBB.Scripting
{
    public partial class ScriptCore
    {
        internal void LoadingLists_Init()
        {
            //Для каждого типа
            foreach (KeyValuePair<string, ScOType_ContentObject> kVP_COType in contentObjectTypes)
            {
                //Берём модуль
                AScriptModule module = modules[kVP_COType.Value.ParentModuleIndex];

                //Инициализируем загрузочный список
                module.LoadingList_Init(kVP_COType.Key);
            }
        }

        internal void ContentObject_Loading(
            string cOTypeCode, LO_Block cOLO)
        {
            modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].ContentObject_Loading(
                cOTypeCode, cOLO);
        }

        internal void ContentLists_Init()
        {
            //Для каждого типа
            foreach(KeyValuePair<string, ScOType_ContentObject> kVP_COType in contentObjectTypes)
            {
                //Берём модуль
                AScriptModule module = modules[kVP_COType.Value.ParentModuleIndex];

                //Инициализируем загрузочный список
                module.ContentList_Init(kVP_COType.Key);
            }
        }
    }
}
