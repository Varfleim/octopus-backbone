using Leopotam.EcsProto;

using System;
using System.Collections.Generic;

using UnityEngine;

namespace GBB.Scripting
{
    public enum ValueType
    {
        Bool,
        Value,
        String
    }

    public enum DataValueType
    {
        None,
        Bool,
        Value,
        String,
        Scope
    }

    public enum ContentObjectEntryMode
    {
        error =0,
        create = 1,
        replace = 2,
        inject = 3,
        replace_or_create = 4,
        inject_or_create = 5
    }

    public sealed partial class ScriptCore : MonoBehaviour
    {
        internal ProtoWorld world;

        AScriptModule[] modules;

        #region Main
        internal const char assignOperator = '=';

        internal const char openedBracket = '{';
        internal const char closedBracket = '}';

        internal const char divideOperator = '.';

        bool ScriptingType_GetIndex(
            Dictionary<string, int> scriptingTypeIndexes,
            string scriptingTypeCode, out int scriptingTypeIndex)
        {
            scriptingTypeIndex = -1;

            //���� ������� �������� ���������� ���
            if(scriptingTypeIndexes.ContainsKey(scriptingTypeCode))
            {
                //���������� ������ ����
                scriptingTypeIndex = scriptingTypeIndexes[scriptingTypeCode];

                return true;
            }

            return false;
        }
        #endregion

        #region Scope
        readonly Dictionary<string, ScOT_Scope> scopeTypes = new()
        {
            { scopeTypeNone, new(
                -1, 
                0) }
        };
        public const string scopeTypeNone = "none";

        internal bool Scope_IsExist(
            string scopeTypeCode)
        {
            return scopeTypes.ContainsKey(scopeTypeCode);
        }
        #endregion

        #region DataGetter
        readonly Dictionary<string, ScOT_DataGetter> dataGetterTypes = new();
        readonly Dictionary<string, int> dataGetterTypeModules = new();
        readonly Dictionary<string, int> dataGetterTypeIndexes = new();
        readonly List<string> dataGetterTypeCodes = new();
        readonly List<DataValueType> dataGetterTypeValueTypes = new();

        Queue<string> DataGetterString_GetCodesChain(
            string dGString)
        {
            Queue<string> queue = new();

            //Читаем строку
            int cursor = 0;
            while(cursor < dGString.Length)
            {
                char curChar = dGString[cursor];

                //Если текущий символ - оператор разделения
                if(curChar == divideOperator)
                {
                    queue.Enqueue(dGString[..cursor]);
                    dGString = dGString[(cursor + 1)..];

                    cursor = 0;
                }
                //Иначе, если курсор достиг конца строки
                else if(cursor == dGString.Length - 1)
                {
                    queue.Enqueue(dGString);

                    break;
                }
                else
                {
                    cursor++;
                }
            }

            return queue;
        }

        /// <summary>
        /// ������ �� ���� �������� ������ ��� ������� ����������
        /// </summary>
        /// <param name="dGTypeCode"></param>
        /// <param name="dGTypeIndex"></param>
        /// <returns></returns>
        internal bool DataGetterType_GetIndex(
            string dGTypeCode, out int dGTypeIndex)
        {
            return ScriptingType_GetIndex(
                dataGetterTypeIndexes,
                dGTypeCode, out dGTypeIndex);
        }

        public string DataGetterType_GetCode(
            int dGTypeIndex)
        {
            return dataGetterTypeCodes[dGTypeIndex];
        }

        public DataValueType DataGetterType_GetValueType(
            int dGTypeIndex)
        {
            return dataGetterTypeValueTypes[dGTypeIndex];
        }
        
        internal bool DataGetter_Float_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<float> currentDG)
        {
            return modules[dataGetterTypeModules[dGTypeCode]].DataGetter_Float_GetObject(
                dGTypeCode, previousDG,
                out currentDG);
        }

        internal bool DataGetter_String_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<string> currentDG)
        {
            return modules[dataGetterTypeModules[dGTypeCode]].DataGetter_String_GetObject(
                dGTypeCode, previousDG,
                out currentDG);
        }

        internal bool DataGetter_Entity_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<ProtoEntity> currentDG)
        {
            return modules[dataGetterTypeModules[dGTypeCode]].DataGetter_Entity_GetObject(
                dGTypeCode, previousDG,
                out currentDG);
        }
        #endregion

        #region Selection
        public const string assignmentSelectionSelectedObjects = "selected_objects";

        public static SO_Block SelectionStandard
        {
            get
            {
                return selectionStandard;
            }
        }
        private static SO_Block selectionStandard;
        #endregion
        #region List
        readonly Dictionary<string, int> listPrefixModules = new();
        readonly Dictionary<string, int> listEntityModules = new();
        readonly Dictionary<string, int> listTypeIndexes = new();
        readonly List<string> listTypeCodes = new();

        /// <summary>
        /// ������ �� ���� �������� ������ ��� ������� ����������
        /// </summary>
        /// <param name="listTypeCode"></param>
        /// <param name="listTypeIndex"></param>
        /// <returns></returns>
        internal bool ListType_GetIndex(
            string listTypeCode, out int listTypeIndex)
        {
            return ScriptingType_GetIndex(
                listTypeIndexes,
                listTypeCode, out listTypeIndex);
        }

        internal string ListTypeCode_GetPrefix(
            string listTypeCode)
        {
            foreach(KeyValuePair<string, int> kVP_Prefix in listPrefixModules)
            {
                if (listTypeCode.StartsWith(kVP_Prefix.Key))
                {
                    return kVP_Prefix.Key;
                }
            }

            throw new Exception(listTypeCode);
        }

        internal string ListTypeCode_GetEntity(
            string listTypeCode)
        {
            foreach(KeyValuePair<string, int> kVP_Entity in listEntityModules)
            {
                if (listTypeCode.EndsWith(kVP_Entity.Key))
                {
                    return kVP_Entity.Key;
                }
            }

            throw new Exception(listTypeCode);
        }

        [Obsolete]
        public string ListType_GetCode(
            int listTypeIndex)
        {
            return listTypeCodes[listTypeIndex];
        }

        internal bool DataGetter_List_GetObject(
            string listTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<List<ProtoEntity>> list)
        {
            //��������� ��� �� ������� � ��������
            string listPrefixCode = ListTypeCode_GetPrefix(listTypeCode);
            string listEntityCode = ListTypeCode_GetEntity(listTypeCode);

            return modules[listEntityModules[listEntityCode]].DataGetter_List_GetObjectByEntity(
                listPrefixCode, listEntityCode, previousDG,
                out list);
        }

        internal bool DataGetter_List_GetObjectByPrefix<TEntityType>(
            string listPrefixCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<List<ProtoEntity>> list) where TEntityType : struct
        {
            return modules[listPrefixModules[listPrefixCode]].DataGetter_List_GetPrefixObject<TEntityType>(
                listPrefixCode, previousDG,
                out list);
        }
        #endregion

        #region PlayerAction
        readonly Dictionary<string, int> playerActionTypeModules = new();
        readonly Dictionary<string, int> playerActionTypeIndexes = new();
        readonly List<string> playerActionTypeCodes = new();

        internal bool PlayerAction_GetObject(
            string pATypeCode, string pAStr, out APlayerAction pA)
        {
            //������ ������ ��������
            pA = null;

            //���� ������� �������� ���������� ���
            if(playerActionTypeModules.ContainsKey(pATypeCode))
            {
                //�������� ������ �������� �� ������
                pA = modules[playerActionTypeModules[pATypeCode]].PlayerAction_GetObject(
                    pATypeCode, pAStr);

                return true;
            }

            return false;
        }
        #endregion

        #region ContentObjectType
        internal const string assignmentContentObjectEntryMode = "entry_mode";

        readonly Dictionary<string, ScOType_ContentObject> contentObjectTypes = new();
        readonly Dictionary<string, int> contentObjectTypeModules = new();

        internal ref string[] ContentObjectTypeCodes
        {
            get
            {
                return ref contentObjectTypeCodes;
            }
        }
        private string[] contentObjectTypeCodes;

        internal SO_Block ContentObjectTypeStandard_GetObject(
            string cOTypeCode)
        {
            return modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].ContentObjectTypeStandard_GetObject(cOTypeCode);
        }

        void ScriptingObjectList_GetObjects(
            List<string> scriptingObjects,
            string scriptingObjectList)
        {
            //����� ������ �� �������
            int cursor = 0;

            //������ ������
            while (cursor < scriptingObjectList.Length)
            {
                char curChar = scriptingObjectList[cursor];

                //���� ������� ������ ������������
                if (curChar == assignOperator)
                {
                    //�������� ���������� �� ���������� �������
                    int innerCursor = cursor + 1;

                    //������� ������
                    int openedBracket = 0;
                    int closedBracket = 0;

                    //������ ������
                    while (innerCursor < scriptingObjectList.Length)
                    {
                        char innerCurChar = scriptingObjectList[innerCursor];

                        if (innerCurChar == ScriptCore.openedBracket)
                        {
                            openedBracket++;
                        }
                        else if (innerCurChar == ScriptCore.closedBracket)
                        {
                            closedBracket++;
                        }

                        //���� ������� ������ - ����� ������ � ���������� ������ �����, �� ���� ������
                        if (innerCurChar == '\n' && openedBracket == closedBracket)
                        {
                            //���������� ������� � ������ � ������� �� �������� ������
                            scriptingObjects.Add(scriptingObjectList.Substring(0, innerCursor + 1));
                            scriptingObjectList = scriptingObjectList.Remove(0, innerCursor + 1);

                            //�������� ������ ������ ������
                            cursor = 0;

                            break;
                        }

                        innerCursor++;
                    }

                    //���� ������ ��� ������, ��������� �� ��������� ��������
                    if (cursor == 0)
                    {
                        continue;
                    }
                }

                cursor++;
            }
        }

        internal bool Module_GetScriptedObjectIndex(
            string scriptedObjectTypeCode,
            string scriptedObjectCode,
            out int scriptedObjectIndex)
        {
            return modules[contentObjectTypeModules[scriptedObjectTypeCode]].ScriptedObject_GetIndex(
                scriptedObjectTypeCode,
                scriptedObjectCode,
                out scriptedObjectIndex);
        }
        #endregion
    }
}
