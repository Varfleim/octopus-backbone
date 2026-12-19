using System;
using System.Linq;
using System.Collections.Generic;

using UnityEngine;

using Leopotam.EcsProto;

namespace GBB.Scripting
{
    public partial class ScriptCore
    {
        private bool isContentObjectTypesInited;

        internal List<AScriptModule> tempModules = new();

        internal void ScriptModule_Add(
            AScriptModule scriptModule)
        {
            tempModules.Add(scriptModule);
        }

        internal void ScriptModules_Init()
        {
            //Формируем массив модулей и уничтожаем список
            modules = tempModules.ToArray();
            tempModules = null;

            //Для каждого модуля
            for (int a = 0; a < modules.Length; a++)
            {
                //Инициализируем модуль
                modules[a].Init(
                    world,
                    this);

                //Регистрируем коды модуля поэтапно

                //Регистрируем типы областей
                Module_ScopeTypes_Registration(a);

                //Регистрируем типы вычислителей
                Module_DataGetterTypes_Registration(a);

                //Регистрируем префиксы списков
                Module_Codes_Registration(
                    listPrefixModules,
                    in modules[a].ListPrefixCodes, a);
                //Регистрируем сущности списков
                Module_Codes_Registration(
                    listEntityModules,
                    in modules[a].ListEntityCodes, a);

                //Регистрируем типы действий игрока
                Module_Codes_Registration(
                    playerActionTypeModules,
                    in modules[a].PlayerActionTypeCodes, a);


                //Регистрируем типы объектов контента
                Module_ContentObjectTypes_Registration(a);
            }
            //Инициализируем типы вычислителей
            Modules_DataGetterTypes_Init();

            //Инициализируем типы списков
            Modules_ListTypes_Init();

            //Инициализируем универсальный стандарт выборки
            SelectionStandard_Init();

            //Инициализируем типы действий игрока
            Modules_PlayerActionTypes_Init();

            //Отмечаем, что типы объектов контента инициализированы
            contentObjectTypeCodes = contentObjectTypes.Keys.ToArray();
            isContentObjectTypesInited = true;

            //Инициалиализируем типы стандартов объектов контента
            Modules_ContentObjectTypes_Init();

#if DEBUG
            //Выводим все существующие ключевые слова
            AllCodes_Print();
#endif
        }

        void Module_Codes_Registration(
            Dictionary<string, int> codesDict,
            in string[] codes, int moduleIndex)
        {
            //Для каждого слова 
            for (int a = 0; a < codes.Length; a++)
            {
                //Заносим слово в словарь
                codesDict.Add(codes[a], moduleIndex);
            }
        }

        void AllCodes_Print()
        {
            string stringToPrint = nameof(scopeTypes) + ":\n";
            stringToPrint += String.Format(
                "{0, -20} | {1, -40}\n",
                "ScopeTypeCode",
                "ScriptModuleCode");
            foreach(KeyValuePair<string, ScOT_Scope> kVP_ScopeType in scopeTypes)
            {
                stringToPrint += String.Format(
                    "{0, -20} | {1, -40}\n",
                    kVP_ScopeType.Key,
                    modules[kVP_ScopeType.Value.ParentModuleIndex >= 0 ? kVP_ScopeType.Value.ParentModuleIndex : 0].GetType());
            }
            Debug.LogWarning(stringToPrint);
            
            stringToPrint = nameof(dataGetterTypes) + ":\n";
            stringToPrint += String.Format(
                "{0, -20} | {1, -15} | {2, -40}\n",
                "DataGetterTypeCode",
                "DataValueType",
                "ScriptModuleCode");
            foreach(KeyValuePair<string, ScOT_DataGetter> kVP_DGType in dataGetterTypes)
            {
                stringToPrint += String.Format(
                    "{0, -20} | {1, -8} | {2, -40}\n",
                    kVP_DGType.Key,
                    kVP_DGType.Value.SelfValueType,
                    modules[kVP_DGType.Value.ParentModuleIndex].GetType());
            }
            Debug.LogWarning(stringToPrint);

            //Codes_Print($"{nameof(dataGetterTypeModules)}:", dataGetterTypeModules);

            Codes_Print($"{nameof(listPrefixModules)}:", listPrefixModules);
            Codes_Print($"{nameof(listEntityModules)}:", listEntityModules);

            Codes_Print($"{nameof(playerActionTypeModules)}:", playerActionTypeModules);

            stringToPrint = nameof(contentObjectTypes) + ":\n";
            stringToPrint += String.Format(
                "{0, -20} | {1, -15} | {2, -40}\n",
                "ContentObjectTypeCode",
                "DataValueType",
                "ScriptModuleCode");
            foreach (KeyValuePair<string, ScOType_ContentObject> kVP_COType in contentObjectTypes)
            {
                stringToPrint += String.Format(
                    "{0, -20} | {1, -8} | {2, -40}\n",
                    kVP_COType.Key,
                    kVP_COType.Value.Scope,
                    modules[kVP_COType.Value.ParentModuleIndex].GetType());
            }
            Debug.LogWarning(stringToPrint);
            //Codes_Print($"{nameof(contentObjectTypeModules)}:", contentObjectTypeModules);
        }

        void Codes_Print(
            string dictName,
            Dictionary<string, int> codes)
        {
            string stringToPrint = dictName;

            foreach (KeyValuePair<string, int> kVP_Code in codes)
            {
                stringToPrint += "\n" + $"{kVP_Code.Key} | {modules[kVP_Code.Value].GetType()}";
            }

            Debug.LogWarning(stringToPrint);
        }

        #region Scope
        void Module_ScopeTypes_Registration(
            int moduleIndex)
        {
            //Для каждого кода
            for(int a = 0; a < modules[moduleIndex].ScopeTypeCodes.Length; a++)
            {
                //Берём код и заносим тип в словарь
                string scopeTypeCode = modules[moduleIndex].ScopeTypeCodes[a];
                scopeTypes.Add(
                    scopeTypeCode, new(
                        moduleIndex,
                        scopeTypes.Count));
            }
        }
        #endregion

        #region DataGetter
        void Module_DataGetterTypes_Registration(
            int moduleIndex)
        {
            //Для каждого кода
            for(int a = 0; a < modules[moduleIndex].DataGetterTypeCodes.Length; a++)
            {
                //Берём код и заносим тип в словарь
                string dGTypeCode = modules[moduleIndex].DataGetterTypeCodes[a];
                dataGetterTypes.Add(
                    dGTypeCode, new(
                        moduleIndex,
                        dataGetterTypes.Count, modules[moduleIndex].DataGetterType_GetValueType(dGTypeCode)));
            }
        }

        void Modules_DataGetterTypes_Init()
        {
            //Для каждого типа
            foreach(KeyValuePair<string, ScOT_DataGetter> kVP_DGType in dataGetterTypes)
            {
                //Берём модуль
                AScriptModule module = modules[kVP_DGType.Value.ParentModuleIndex];

                //Инициализируем тип вычислителя
                module.DataGetterType_Init(kVP_DGType.Key);

                //Определяем исходные области вычислителя
                string[] fromScopes = module.DataGetterType_GetFromScopes(kVP_DGType.Key);
                kVP_DGType.Value.FromScopes = new();
                for (int a = 0; a < fromScopes.Length; a++)
                {
                    //Если такой тип области существует, заносим его в список
                    if (scopeTypes.TryGetValue(
                        fromScopes[a], out ScOT_Scope scopeType))
                    {
                        kVP_DGType.Value.FromScopes.Add(fromScopes[a]);
                    }
                }

                //Определяем индекс типа вычислителя
                //int dGTypeIndex = dataGetterTypeIndexes.Count;

                //Инициализируем тип вычислителя и определяем тип значения
                //modules[kVP_DGType.Value.ParentModuleIndex].DataGetterType_Init(
                //    kVP_DGType.Key, out DataValueType valueType);

                //Сообщаем об ошибке, если тип значения не определён
                //if (valueType == DataValueType.None)
                //{
                //    Debug.LogError("Тип значения типа вычислителя " + kVP_DGType.Key + " не определён!");
                //}

                //Заносим тип в списки
                //dataGetterTypeIndexes.Add(kVP_DGType.Key, dGTypeIndex);
                //dataGetterTypeCodes.Add(kVP_DGType.Key);
                //dataGetterTypeValueTypes.Add(valueType);
            }
        }
        #endregion

        #region Selection
        void SelectionStandard_Init()
        {
            Dictionary<string, SO_Assignment> selectionAssignments = new()
            {
                { assignmentSelectionSelectedObjects, new(
                    true, new SO_Scalar(StringStandard)) }
            };

            selectionStandard = new(
                true,
                null, selectionAssignments, null);
        }
        #endregion
        #region List
        void Modules_ListTypes_Init()
        {
            //Для каждого типа сущности
            foreach (KeyValuePair<string, int> kVP_Entity in listEntityModules)
            {
                //Для каждого префикса
                foreach (KeyValuePair<string, int> kVP_Prefix in listPrefixModules)
                {
                    //Формируем тип списка
                    string listTypeCode = kVP_Prefix.Key + kVP_Entity.Key;

                    //Определяем индекс типа списка
                    int listTypeIndex = listTypeIndexes.Count;

                    //Инициализируем тип списка
                    modules[kVP_Entity.Value].ListType_Init(
                        kVP_Prefix.Key, kVP_Entity.Key);

                    //Заносим тип в списки
                    listTypeIndexes.Add(listTypeCode, listTypeIndex);
                    listTypeCodes.Add(listTypeCode);
                }
            }
        }

        internal void ListType_InitByPrefix<TEntityType>(
            string listPrefixCode) where TEntityType : struct
        {
            modules[listPrefixModules[listPrefixCode]].ListPrefix_Init<TEntityType>(listPrefixCode);
        }
        #endregion

        #region PlayerAction
        void Modules_PlayerActionTypes_Init()
        {
            //Для каждого типа
            foreach (KeyValuePair<string, int> kVP_Type in playerActionTypeModules)
            {
                //Определяем индекс типа действия
                int playerActionTypeIndex = playerActionTypeIndexes.Count;

                //Запрашиваем инициализацию типа действия модулем
                modules[kVP_Type.Value].PlayerAction_Init(kVP_Type.Key);

                //Заносим тип в списки
                playerActionTypeIndexes.Add(kVP_Type.Key, playerActionTypeIndex);
                playerActionTypeCodes.Add(kVP_Type.Key);
            }
        }
        #endregion

        #region ContentObjectType
        void Module_ContentObjectTypes_Registration(
            int moduleIndex)
        {
            //Для каждого кода
            for(int a = 0; a < modules[moduleIndex].ContentObjectTypeCodes.Length; a++)
            {
                //Берём код и заносим тип в словарь
                string cOTypeCode = modules[moduleIndex].ContentObjectTypeCodes[a];
                contentObjectTypes.Add(
                    cOTypeCode, new(
                        moduleIndex,
                        contentObjectTypes.Count));
            }
        }

        void Modules_ContentObjectTypes_Init()
        {
            //Для каждого типа
            foreach(KeyValuePair<string, ScOType_ContentObject> kVP_COType in contentObjectTypes)
            {
                //Берём модуль
                AScriptModule module = modules[kVP_COType.Value.ParentModuleIndex];

                //Определяем исходную область типа
                string scopeTypeCode = module.ContentObjectType_GetScopeType(kVP_COType.Key);
                //Если такой тип области существует, заносим его в тип объекта
                if(scopeTypes.TryGetValue(
                    scopeTypeCode, out ScOT_Scope scopeType))
                {
                    kVP_COType.Value.Scope = scopeTypeCode;
                }

                //Инициализируем стандарт типа
                module.ContentObjectTypeStandard_Init(kVP_COType.Key);
            }
        }
        #endregion
    }
}
