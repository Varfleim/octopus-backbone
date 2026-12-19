
using System.Collections.Generic;
using System.Linq;

using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace GBB.Scripting
{
    internal sealed class S_Content_Loading : ASystem, IProtoInitSystem
    {
        [DI] ScriptCore scriptCore;

        public void Init(IProtoSystems systems)
        {
            //Инициализируем временные списки объектов
            scriptCore.LoadingLists_Init();

            //Загружаем объекты
            ContentObjects_Loading();

            //Сохраняем итоговые массивы
            scriptCore.ContentLists_Init();
        }

        void ContentObjects_Loading()
        {
            //Пока есть объекты на загрузку
            //while (scriptCore.contentObjectsValidated.Count > 0)
            //{
            //    //Берём коды оставшихся типов объектов
            //    string[] remainedCOTypeCodes = scriptCore.contentObjectsValidated.Keys.ToArray();

            //    //Для каждого типа объектов
            //    for (int a = remainedCOTypeCodes.Length - 1; a >= 0; a--)
            //    {
            //        //Берём словарь типа объектов
            //        Dictionary<string, List<LO_Block>> cOTypeDictionary = scriptCore.contentObjectsValidated[remainedCOTypeCodes[a]];

            //        //Берём коды оставшихся объектов
            //        string[] remainedCOCodes = cOTypeDictionary.Keys.ToArray();

            //        //Для каждого кода объекта
            //        for (int b = remainedCOCodes.Length - 1; b >= 0; b--)
            //        {
            //            //Берём список объектов
            //            List<LO_Block> cOList = cOTypeDictionary[remainedCOCodes[b]];

            //            //Для каждого объекта в списке
            //            for (int c = cOList.Count - 1; c >= 0; c--)
            //            {

            //            }
            //        }
            //    }
            //}
            ////Для каждого типа объектов
            //foreach(KeyValuePair<string, Dictionary<string, List<LO_Block>>> kVP_Dictionary in scriptCore.contentObjectsValidated)
            //{
            //    //Для каждого кода объекта
            //    foreach (KeyValuePair<string, List<LO_Block>> kVP_COList in kVP_Dictionary.Value)
            //    {
            //        //Для каждого объекта в списке
            //        for(int a = 0; a <  kVP_COList.Value.Count; a++)
            //        {
            //            //Загружаем объект
            //            scriptCore.ContentObject_Loading(
            //                kVP_Dictionary.Key, kVP_COList.Value[a]);
            //        }
            //    }
            //}
        }
    }
}
