
using System;
using System.Collections.Generic;

using UnityEngine;

using Leopotam.EcsProto;

namespace GBB.Scripting
{
    public abstract class AScriptModule : MonoBehaviour
    {
        protected ProtoWorld world;

        protected ScriptCore core;

        #region Init
        internal void Init(
            ProtoWorld world,
            ScriptCore core)
        {
            this.world = world;

            this.core = core;
        }
        #endregion

        #region Main
        protected bool Parameters_TryGetValue(
            Dictionary<string, string> parameters, string parameterCode, 
            out int intValue)
        {
            intValue = -1;

            //���� ���� ��������� ���� � �������, ���� ���
            if (parameters.TryGetValue(parameterCode, out string strValue))
            {
                //�������� ������������� �������� � ����� �����
                return int.TryParse(strValue, out intValue);
            }
            else
            {
                return false;
            }
        }

        protected bool Parameters_TryGetValue(
            Dictionary<string, string> parameters, string parameterCode,
            out string strValue)
        {
            //���� ���� ��������� ���� � �������, ���� ���
            if (parameters.TryGetValue(parameterCode, out strValue))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        protected List<string> StringsList_GetStrings(
            string stringsListStr)
        {
            //������ ������ ��� �����
            List<string> strings = new();

            //����� ������
            int cursor = 0;

            //������ ������
            while (cursor < stringsListStr.Length)
            {
                char curChar = stringsListStr[cursor];

                //���� ������� ������ - ����� ������
                if(curChar == '\n')
                {
                    //������� � ������ ������ �� ����� �������
                    strings.Add(stringsListStr.Substring(0, cursor));
                    stringsListStr = stringsListStr.Remove(0, cursor + 1);

                    //�������� ������ ������ ������
                    cursor = 0;

                    continue;
                }

                cursor++;
            }

            return strings;
        }

        protected bool StringToBool(
            string str)
        {
            if(str == "true")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Validation
        protected void Assignment_SkipCodedValues(
            LO_Block parentBlock,
            string assignmentCode)
        {
            if (parentBlock.Assignment_TryGet(
                assignmentCode, out LO_Assignment assignment)
                && assignment.IsStructureValid)
            {
                assignment.ValueScalar.IsCodedValuesValid = true;
                assignment.IsCodedValuesValid = true;
            }
        }

        protected void Block_SkipCodedValues(
            LO_Block parentBlock,
            string blockCode)
        {
            if (parentBlock.Block_TryGet(
                blockCode, out LO_Block block)
                && block.IsStructureValid)
            {
                for (int a = 0; a < block.scalars.Count; a++)
                {
                    block.scalars[a].IsCodedValuesValid = block.scalars[a].IsStructureValid;
                }

                for (int a = 0; a < block.assignments.Count; a++)
                {
                    Assignment_SkipCodedValues(
                        block,
                        block.assignments[a].KeyScalar.ValueString);
                }

                for (int a = 0; a < block.blocks.Count; a++)
                {
                    Block_SkipCodedValues(
                        block,
                        block.blocks[a].KeyScalar.ValueString);
                }

                block.IsCodedValuesValid = true;
            }
        }

        protected internal static void Assignment_SkipScriptedValues(
            LO_Block parentBlock,
            string assignmentCode)
        {
            if (parentBlock.Assignment_TryGet(
                assignmentCode, out LO_Assignment assignment)
                && assignment.IsScriptedValuesValid == false
                && assignment.IsCodedValuesValid)
            {
                assignment.ValueScalar.IsScriptedValuesValid = true;
                assignment.IsScriptedValuesValid = true;
            }
        }

        protected void Block_SkipScriptedValues(
            LO_Block parentBlock,
            string blockCode)
        {
            if (parentBlock.Block_TryGet(
                blockCode, out LO_Block block)
                && block.IsScriptedValuesValid == false
                && block.IsCodedValuesValid)
            {
                for (int a = 0; a < block.scalars.Count; a++)
                {
                    block.scalars[a].IsScriptedValuesValid = block.scalars[a].IsCodedValuesValid;
                }

                for (int a = 0; a < block.assignments.Count; a++)
                {
                    Assignment_SkipScriptedValues(
                        block,
                        block.assignments[a].KeyScalar.ValueString);
                }

                for (int a = 0; a < block.blocks.Count; a++)
                {
                    Block_SkipCodedValues(
                        block,
                        block.blocks[a].KeyScalar.ValueString);
                }

                block.IsScriptedValuesValid = true;
            }
        }

        protected bool Assignment_CheckContentObjectLink(
            LO_Block parentBlock,
            string cOTypeCode, string assignmentCode)
        {
            //Если блок содержит такое присваивание и оно прошло этап кодовых значений
            if (parentBlock.Assignment_TryGet(
                assignmentCode, out LO_Assignment assignment))
            {
                //Если присваивание уже прошло валидацию
                if (assignment.IsScriptedValuesValid)
                {
                    return true;
                }

                //Если объект с таким кодом уже валидирован
                if (core.ContentObject_IsValidated(
                    cOTypeCode, assignment.ValueScalar.ValueString))
                {
                    assignment.ValueScalar.IsScriptedValuesValid = true;
                    assignment.IsScriptedValuesValid = true;

                    return true;
                }
                //Иначе возвращаем, валидируется ли ещё объект
                else
                {
                    if(core.ContentObject_IsValidating(
                        cOTypeCode, assignment.ValueScalar.ValueString))
                    {
                        return true;
                    }
                    else
                    {
                        parentBlock.Assignment_Remove(assignmentCode);

                        return false;
                    }
                }
            }
            //Иначе проверка не требуется
            else
            {
                return false;
            }
        }

        protected void COLO_ReplaceAssignment(
            LO_Block baseCOLO, LO_Block replaceCOLO,
            string assignmentCode)
        {
            //Если целевое присваивание есть
            if(replaceCOLO.Assignment_TryGet(
                assignmentCode, out LO_Assignment targetAssignment)
                && targetAssignment.IsScriptedValuesValid)
            {
                //Проходим по всем присваиваниям и удаляем целевые
                for(int a = baseCOLO.assignments.Count - 1; a >= 0; a--)
                {
                    if (baseCOLO.assignments[a].KeyScalar.ValueString == assignmentCode)
                    {
                        baseCOLO.assignments.RemoveAt(a);
                    }
                }

                //Добавляем присваивание
                baseCOLO.assignments.Add(targetAssignment);
            }
        }

        protected void COLO_ReplaceBlock(
            LO_Block baseCOLO, LO_Block replaceCOLO,
            string blockCode)
        {
            //Если целевой блок есть
            if(replaceCOLO.Block_TryGet(
                blockCode, out LO_Block targetBlock)
                && targetBlock.IsScriptedValuesValid)
            {
                //Проходим по всем блокам и удаляем целевые
                for(int a = baseCOLO.blocks.Count - 1;a >= 0; a--)
                {
                    if (baseCOLO.blocks[a].KeyScalar.ValueString == blockCode)
                    {
                        baseCOLO.blocks.RemoveAt(a);
                    }
                }

                //Добавляем блок
                baseCOLO.blocks.Add(targetBlock);
            }
        }

        protected void COLO_InjectAssignment(
            LO_Block baseCOLO, LO_Block injectCOLO,
            string assignmentCode)
        {
            //Если целевое присваивание есть
            if (injectCOLO.Assignment_TryGet(
                assignmentCode, out LO_Assignment targetAssignment)
                && targetAssignment.IsScriptedValuesValid)
            {
                //Если такое присваивание есть в базовом COLO, возвращаем ошибку
                if (baseCOLO.Assignment_TryGet(
                    assignmentCode, out LO_Assignment baseAssignment)
                    && baseAssignment.IsScriptedValuesValid)
                {
                    Debug.LogWarning("Целевое присваивание уже есть, инъекция невозможна!");
                }
                //Иначе добавляем присваивание
                else
                {
                    baseCOLO.assignments.Add(targetAssignment);
                }
            }
        }

        protected void COLO_InjectBlock(
            LO_Block baseCOLO, LO_Block injectCOLO,
            string blockCode)
        {
            //Если целевой блок есть
            if (injectCOLO.Block_TryGet(
                blockCode, out LO_Block targetBlock)
                && targetBlock.IsScriptedValuesValid)
            {
                //Если такой блок есть в базовом COLO, добавляем к нему компоненты
                if (baseCOLO.Block_TryGet(
                    blockCode, out LO_Block baseBlock)
                    && baseBlock.IsScriptedValuesValid)
                {
                    //Для каждого скаляра
                    for (int a = 0; a < targetBlock.scalars.Count; a++)
                    {
                        if (targetBlock.scalars[a].IsScriptedValuesValid)
                        {
                            baseBlock.scalars.Add(targetBlock.scalars[a]);
                        }
                    }

                    //Для каждого присваивания
                    for (int a = 0; a < targetBlock.assignments.Count; a++)
                    {
                        COLO_InjectAssignment(
                            baseBlock, targetBlock, targetBlock.assignments[a].KeyScalar.ValueString);
                    }

                    //Для каждого блока
                    for (int a = 0; a < targetBlock.blocks.Count; a++)
                    {
                        COLO_InjectBlock(
                            baseBlock, targetBlock, targetBlock.blocks[a].KeyScalar.ValueString);
                    }
                }
                //Иначе добавляем блок
                else
                {
                    baseCOLO.blocks.Add(targetBlock);
                }
            }
        }
        #endregion

        #region Loading
        internal protected virtual void LoadingList_Init(
            string cOTypeCode)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        internal protected virtual void ContentObject_Loading(
            string cOTypeCode, LO_Block cOLO)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        internal protected virtual void ContentList_Init(
            string cOTypeCode)
        {
            throw new NotImplementedException(cOTypeCode);
        }
        #endregion

        #region Scope
        protected internal virtual ref string[] ScopeTypeCodes
        {
            get
            {
                return ref scopeTypeCodes;
            }
        }
        string[] scopeTypeCodes = { };
        #endregion

        #region DataGetter
        protected internal virtual ref string[] DataGetterTypeCodes
        {
            get
            {
                return ref dataGetterTypeCodes;
            }
        }
        string[] dataGetterTypeCodes = { };

        protected internal virtual DataValueType DataGetterType_GetValueType(
            string dGTypeCode)
        {
            throw new NotImplementedException(dGTypeCode);
        }

        protected internal virtual void DataGetterType_Init(
            string dGTypeCode)
        {
            throw new NotImplementedException(dGTypeCode);
        }

        protected internal virtual string[] DataGetterType_GetFromScopes(
            string dGTypeCode)
        {
            throw new NotImplementedException(dGTypeCode);
        }

        protected internal virtual string DataGetterType_Scope_GetScopeType(
            string dGTypeCode)
        {
            throw new NotImplementedException(dGTypeCode);
        }

        [Obsolete]
        protected internal virtual void DataGetterType_Init(
            string dGTypeCode, out DataValueType valueType)
        {
            valueType = DataValueType.None;
        }

        protected bool DataGetter_GetValueType(
            string dGStr, out DataValueType valueType)
        {
            //Определяем тип вычислителя
            string dGTypeCode = "";

            //Считываем строку
            int cursor = dGStr.Length - 1;
            while(cursor >= 0)
            {
                char curChar = dGStr[cursor];

                //Если текущий символ - оператор разделения
                if(curChar == ScriptCore.divideOperator)
                {
                    //���� ����� ������
                    dGTypeCode = dGStr[(cursor + 1)..];
                }
                //�����, ���� ��������� ����� ������
                else if(cursor == 0)
                {
                    //��� ������ - ���
                    dGTypeCode = dGStr;

                    break;
                }
                else
                {
                    cursor--;
                }
            }

            //���� ���������� ����� ��� �����������
            if (core.DataGetterType_GetIndex(
                dGTypeCode, out int dGTypeIndex))
            {
                valueType = core.DataGetterType_GetValueType(dGTypeIndex);

                return true;
            }
            else
            {
                valueType = DataValueType.None;

                return false;
            }
        }

        Queue<string> DataGetter_GetCodesChain(
            string dGChainStr)
        {
            Queue<string> dGTypeChain = new();

            //������ ������
            int cursor = 0;
            while (cursor < dGChainStr.Length)
            {
                char curChar = dGChainStr[cursor];

                //���� ������� ������ - ������ ����������
                if (curChar == ScriptCore.divideOperator)
                {
                    //���� ������ ������
                    dGTypeChain.Enqueue(dGChainStr[..cursor]);
                    dGChainStr = dGChainStr[(cursor + 1)..];
                }
                //�����, ���� ��������� ����� ������
                else if (cursor == dGChainStr.Length - 1)
                {
                    //��� ������ - ���
                    dGTypeChain.Enqueue(dGChainStr);

                    break;
                }
                else
                {
                    cursor++;
                }
            }

            return dGTypeChain;
        }

        protected bool DataGetter_GetChain(
            string dGChainStr,
            out ADM_DataValue lastDG)
        {
            //�������� ������� �� ����������� ����
            Queue<string> dGTypeCodesChain = DataGetter_GetCodesChain(dGChainStr);

            //���������� ����, ������������ � ����������������� �����������
            return DataGetter_GetChain(
                dGTypeCodesChain,
                out lastDG);
        }

        bool DataGetter_GetChain(
            Queue<string> dGTypeCodesChain,
            out ADM_DataValue lastDG)
        {
            lastDG = null;
            return false;
        }

        protected bool DataGetter_Entity_GetChain(
            string dGChainStr, 
            out ADM_DataValueTyped<ProtoEntity> lastDG)
        {
            //�������� ������� �� ����������� ����
            Queue<string> dGTypeCodesChain = DataGetter_GetCodesChain(dGChainStr);

            //���������� ����, ������������ � ����������� ��������
            return DataGetter_Entity_GetChain(
                dGTypeCodesChain,
                out lastDG);
        }

        bool DataGetter_Entity_GetChain(
            Queue<string> dGTypeCodesChain,
            out ADM_DataValueTyped<ProtoEntity> lastDG)
        {
            ADM_DataValueTyped<ProtoEntity> previousDG = null;
            lastDG = null;

            //���� ������� �� �����
            if (dGTypeCodesChain.TryDequeue(out string dGTypeCode))
            {
                //�������� ���������� ����������� ��� null
                DataGetter_Entity_GetChain(
                    dGTypeCodesChain,
                    out previousDG);

                UnityEngine.Debug.LogError(previousDG != null ? previousDG.GetType() : "DataGetterChain is null");

                //���������� ������� �����������
                return core.DataGetter_Entity_GetObject(
                    dGTypeCode, previousDG,
                    out lastDG);
            }

            return false;
        }

        protected internal virtual bool DataGetter_Float_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<float> currentDG)
        {
            throw new NotImplementedException(dGTypeCode);
        }

        protected internal virtual bool DataGetter_String_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<string> currentDG)
        {
            throw new NotImplementedException(dGTypeCode);
        }

        protected internal virtual bool DataGetter_Entity_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<ProtoEntity> currentDG)
        {
            throw new NotImplementedException(dGTypeCode);
        }
        #endregion

        #region DataValueType
        //protected internal virtual ref string[] DataValueTypeCodes
        //{
        //    get
        //    {
        //        return ref dataValueTypeCodes;
        //    }
        //}
        //string[] dataValueTypeCodes = { };

        //protected internal virtual void DataValueType_Init(
        //    string dataValueTypeCode,
        //    out DataValueType valueType)
        //{
        //    valueType = DataValueType.None;
        //}

        //protected bool DataValueType_GetIndex(
        //    string dataValueTypeCode, out int dataValueTypeIndex)
        //{
        //    return core.DataValueType_GetIndex(
        //        dataValueTypeCode, out dataValueTypeIndex);
        //}

        //protected internal virtual ADM_DataValue<float> DataValueType_Float_GetObject(
        //    string dataValueTypeCode)
        //{
        //    return null;
        //}

        //protected internal virtual ADM_DataValue<string> DataValueType_String_GetObject(
        //    string dataValueTypeCode)
        //{
        //    return null;
        //}
        #endregion

        #region Selection
        protected bool Selection_CodedValuesValidation(
            LO_Block cOLO,
            string selectionCode, out LO_Block selection)
        {
            if(cOLO.Block_TryGet(
                selectionCode, out selection))
            {
                if (selection.Assignment_TryGet(
                    ScriptCore.assignmentSelectionSelectedObjects, out LO_Assignment selectedObjects))
                {
                    //Выбираемые объекты валидны, если существует тип области с таким кодом
                    selectedObjects.ValueScalar.IsCodedValuesValid
                        = core.Scope_IsExist(selectedObjects.ValueScalar.ValueString);
                    selectedObjects.IsCodedValuesValid = selectedObjects.ValueScalar.IsCodedValuesValid;

                    if (selectedObjects.IsCodedValuesValid)
                    {
                        selection.IsCodedValuesValid = true;
                        selection.KeyScalar.IsCodedValuesValid = true;

                        return true;
                    }
                    else
                    {
                        cOLO.Block_Remove(selectionCode);

                        return false;
                    }
                }
                else
                {
                    cOLO.Block_Remove(selectionCode);

                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        protected bool Selection_ScriptedValuesValidation(
            LO_Block cOLO,
            string selectionCode, out LO_Block selection)
        {
            if(cOLO.Block_TryGet(
                selectionCode, out selection))
            {
                if (selection.IsScriptedValuesValid)
                {
                    return true;
                }

                if(selection.Assignment_TryGet(
                    ScriptCore.assignmentSelectionSelectedObjects, out LO_Assignment selectedObjects)
                    && selectedObjects.IsCodedValuesValid)
                {
                    selectedObjects.ValueScalar.IsScriptedValuesValid = true;
                    selectedObjects.IsScriptedValuesValid = true;
                }

                selection.IsScriptedValuesValid = true;
                selection.KeyScalar.IsScriptedValuesValid = selection.IsScriptedValuesValid;

                return selection.IsScriptedValuesValid;
            }
            else
            {
                return false;
            }
        }
        #endregion
        #region List
        protected internal virtual ref string[] ListPrefixCodes
        {
            get
            {
                return ref listPrefixCodes;
            }
        }
        private string[] listPrefixCodes = { };
        protected internal virtual ref string[] ListEntityCodes
        {
            get
            {
                return ref listEntityCodes;
            }
        }
        private string[] listEntityCodes = { };

        protected internal virtual void ListType_Init(
            string listPrefixCode, string listEntityCode)
        {
            throw new NotImplementedException(listPrefixCode + listEntityCode);
        }

        protected void ListType_InitPrefix<TEntityType>(
            string listPrefixCode) where TEntityType : struct
        {
            core.ListType_InitByPrefix<TEntityType>(listPrefixCode);
        }

        protected internal virtual void ListPrefix_Init<TEntityType>(
            string listPrefixCode) where TEntityType : struct
        {
             throw new NotImplementedException(listPrefixCode);
        }

        protected bool List_CheckType(
            string listStr)
        {
            //���������� ��� ������
            string listTypeCode = "";

            //������ ������
            int cursor = listStr.Length - 1;
            while (cursor >= 0)
            {
                char curChar = listStr[cursor];

                //���� ������� ������ - ������ ����������
                if (curChar == ScriptCore.divideOperator)
                {
                    //���� ����� ������
                    listTypeCode = listStr[(cursor + 1)..];
                }
                //�����, ���� ��������� ����� ������
                else if (cursor == 0)
                {
                    //��� ������ - ���
                    listTypeCode = listStr;

                    break;
                }
                else
                {
                    cursor--;
                }
            }

            return core.ListType_GetIndex(
                listTypeCode, out int listTypeIndex);
        }

        protected bool DataGetter_List_GetChain(
            string listChainStr,
            out ADM_DataValueTyped<List<ProtoEntity>> list)
        {
            //�������� ������� �� ����������� ����
            Queue<string> listTypeCodesChain = DataGetter_GetCodesChain(listChainStr);

            //���������� ����, ������������ � ����������� ������
            return DataGetter_List_GetChain(
                listTypeCodesChain,
                out list);
        }

        bool DataGetter_List_GetChain(
            Queue<string> listTypeCodesChain,
            out ADM_DataValueTyped<List<ProtoEntity>> list)
        {
            list = null;

            //���� ������� �� �����
            if(listTypeCodesChain.TryDequeue(out string listTypeCode))
            {
                //�������� ���������� ����������� ��� null
                DataGetter_Entity_GetChain(
                    listTypeCodesChain,
                    out ADM_DataValueTyped<ProtoEntity> previousDG);

                UnityEngine.Debug.LogError(previousDG != null ? previousDG.GetType() : "ListChain is null");

                //���������� ������� �����������
                return core.DataGetter_List_GetObject(
                    listTypeCode, previousDG,
                    out list);
            }

            return false;
        }

        protected internal virtual bool DataGetter_List_GetObjectByEntity(
            string listPrefixCode, string listEntityCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<List<ProtoEntity>> list)
        {
            throw new NotImplementedException(listPrefixCode + listEntityCode);
        }

        protected bool DataGetter_List_GetObjectByPrefix<TEntityType>(
            string listPrefixCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<List<ProtoEntity>> list) where TEntityType : struct
        {
            return core.DataGetter_List_GetObjectByPrefix<TEntityType>(
                listPrefixCode, previousDG,
                out list);
        }

        protected internal virtual bool DataGetter_List_GetPrefixObject<TEntityType>(
            string listPrefixCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<List<ProtoEntity>> list) where TEntityType : struct
        {
            throw new NotImplementedException(listPrefixCode);
        }
        #endregion

        #region PlayerAction
        protected internal virtual ref string[] PlayerActionTypeCodes
        {
            get
            {
                return ref playerActionTypeCodes;
            }
        }
        private string[] playerActionTypeCodes = { };

        protected internal virtual void PlayerAction_Init(
            string pATypeCode)
        {
            throw new NotImplementedException(pATypeCode);
        }

        protected void PlayerActions_ReadToArray(
            string pAsStr,
            ref APlayerAction[] pAs)
        {
            //�������� ������ ��������
            List<Tuple<string, string>> pAOnLMBClickObjects = null;//StringsList_GetObjectStrings(pAsStr);

            //������ ������ ��� �������� ������
            List<APlayerAction> tempPA = new();

            //��� ������ ������
            for (int a = 0; a < pAOnLMBClickObjects.Count; a++)
            {
                UnityEngine.Debug.LogWarning(
                    pAOnLMBClickObjects[a].Item1 + " | " + pAOnLMBClickObjects[a].Item2);

                //���� ����� �������� ����������, ������� ��� � ������
                if (PlayerAction_GetObject(
                    pAOnLMBClickObjects[a].Item1, pAOnLMBClickObjects[a].Item2, out APlayerAction pA))
                {
                    tempPA.Add(pA);
                }
            }

            //��������� ������ � ������
            pAs = tempPA.ToArray();
        }

        bool PlayerAction_GetObject(
            string pATypeCode, string pAStr, out APlayerAction pA)
        {
            return core.PlayerAction_GetObject(
                pATypeCode, pAStr, out pA);
        }

        protected internal virtual APlayerAction PlayerAction_GetObject(
            string pATypeCode, string pAStr)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region ContentObjectType
        protected internal virtual ref string[] ContentObjectTypeCodes 
        {
            get
            {
                return ref contentObjectTypeCodes;
            }
        }
        string[] contentObjectTypeCodes = { };

        protected const DataValueType assignmentContentObjectCodeLinkVT = DataValueType.String;

        protected internal virtual string ContentObjectType_GetScopeType(
            string cOTypeCode)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        protected internal virtual void ContentObjectTypeStandard_Init(
            string cOTypeCode)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        protected static SO_Block ContentObjectTypeStandard_New(
            SO_Scalar scalars, Dictionary<string, SO_Assignment> assignments, Dictionary<string, SO_Block> blocks)
        {
            //Заносим в переданные списки элементы по умолчанию
            assignments = assignments == null ? new() : assignments;
            assignments.Add(
                ScriptCore.assignmentContentObjectEntryMode, new(ScriptCore.AssignmentEntryModeStandard));

            return new(
                false,
                scalars, assignments, blocks);
        }

        protected internal virtual SO_Block ContentObjectTypeStandard_GetObject(
            string cOTypeCode)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        protected internal virtual bool ContentObject_CodedValuesValidation(
            string cOTypeCode, LO_Block cOLO)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        protected internal virtual bool ContentObject_ScriptedValuesValidation(
            string cOTypeCode, LO_Block cOLO)
        {  
            throw new NotImplementedException(cOTypeCode);
        }

        protected internal virtual void COLO_Replace(
            string cOTypeCode, LO_Block baseCOLO, LO_Block replaceCOLO)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        protected internal virtual void COLO_Inject(
            string cOTypeCode, LO_Block baseCOLO, LO_Block injectCOLO)
        {
            throw new NotImplementedException(cOTypeCode);
        }

        protected bool ContentObject_FinishScriptedValuesValidation(
            LO_Block cOLO)
        {
            cOLO.IsScriptedValuesValid = true;
            return true;
        }

        protected string ScriptingObject_GetCode(
            string str, out string scriptingObjectStr)
        {
            //�������� �� ������� ���
            scriptingObjectStr = "";
            int cursor = 0;

            //������ ������
            while (cursor < str.Length)
            {
                char curChar = str[cursor];

                //���� ������� ������ - ����� ������, � ���������� - ����������� ������, �� ��� ������
                if (curChar == '\n' && str[cursor - 1] == ScriptCore.openedBracket)
                {
                    //���������� ������ �� ����� �������
                    string scriptingObjectCode = str.Substring(0, cursor - 2);
                    scriptingObjectStr = str.Remove(0, cursor + 1);
                    scriptingObjectStr = scriptingObjectStr.Remove(scriptingObjectStr.Length - 2);

                    //���������� ��� �������
                    return scriptingObjectCode;
                }

                cursor++;
            }

            return "";
        }

        protected internal virtual void ScriptedObjectTemplates_Load(
            string sOTypeCode, List<Tuple<string, string>> sOTemplates)
        {
            throw new NotImplementedException(sOTypeCode);
        }

        protected bool Module_GetScriptedObjectIndex(
            string scriptedObjectTypeCode,
            string scriptedObjectCode,
            out int scriptedObjectIndex)
        {
            return core.Module_GetScriptedObjectIndex(
                scriptedObjectTypeCode,
                scriptedObjectCode,
                out scriptedObjectIndex);
        }

        protected internal virtual bool ScriptedObject_GetIndex(
            string scriptedObjectTypeCode,
            string scriptedObjectCode,
            out int scriptedObjectIndex)
        {
            scriptedObjectIndex = -1;

            return false;
        }
        #endregion
    }
}
