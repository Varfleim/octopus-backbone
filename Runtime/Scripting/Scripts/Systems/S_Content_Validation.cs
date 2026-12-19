
using System;
using System.Collections.Generic;
using System.Linq;

using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

using UnityEngine;

namespace GBB.Scripting
{
    internal sealed class S_Content_Validation : ASystem, IProtoInitSystem
    {
        [DI] ScriptCore scriptCore;

        public void Init(IProtoSystems systems)
        {
            //Инициализируем словари для валидированных объектов
            scriptCore.ContentObjects_InitValidatedDictionaries();

#if DEBUG
            scriptCore.blocks = new();
#endif

            //Валидируем структуру
            ContentObjectTypes_StructureValidation();

            //Валидируем закодированные значения
            ContentObjectTypes_CodedValuesValidation();

            //Валидируем скриптовые значения
            ContentObjectTypes_ScriptedValueValidation();
        }

        #region Structure
        void ContentObjectTypes_StructureValidation()
        {
            //Для каждого типа объектов
            foreach (KeyValuePair<string, Dictionary<string, List<LO_Block>>> kVP_COTypeDictionary in scriptCore.contentObjectsNotValidated)
            {
                //Берём стандарт типа объекта
                SO_Block cOTS = scriptCore.ContentObjectTypeStandard_GetObject(kVP_COTypeDictionary.Key);

                //Для каждого кода объекта
                foreach (KeyValuePair<string, List<LO_Block>> kVP_COList in kVP_COTypeDictionary.Value)
                {
                    //Для каждого объекта в списке
                    for (int a = kVP_COList.Value.Count - 1; a >= 0; a--)
                    {
                        //Валидируем структуру
                        kVP_COList.Value[a].IsStructureValid = Block_StructureValidation(
                            cOTS,
                            kVP_COList.Value[a]);
                        kVP_COList.Value[a].KeyScalar.IsStructureValid = kVP_COList.Value[a].IsStructureValid;

                        //Если структура невалидна, выкидываем объект
                        if (kVP_COList.Value[a].IsStructureValid == false)
                        {
#if DEBUG
                            scriptCore.ContentObjectLO_AddRemoved(kVP_COList.Value[a]);
#endif

                            kVP_COList.Value.RemoveAt(a);

                        }
                    }
                }
            }
        }

        bool Block_StructureValidation(
            SO_Block blockStandard,
            LO_Block blockLO)
        {
            bool check = true;

            //Если должны присутствовать скаляры
            if (blockStandard.IsContainScalars)
            {
                SO_Scalar scalarStandard = blockStandard.scalars;

                bool scalarCheck = false;
                for (int a = blockLO.scalars.Count - 1; a >= 0; a--)
                {
                    //Структура скаляра верна, если корректен его тип значения
                    blockLO.scalars[a].IsStructureValid = Scalar_CheckValueType(
                        scalarStandard,
                        blockLO.scalars[a]);

                    //Если структура невалидна, удаляем
                    if (blockLO.scalars[a].IsStructureValid == false)
                    {
                        blockLO.scalars.RemoveAt(a);
                    }
                    else
                    {
                        scalarCheck = true;
                    }
                }

                check = check || scalarCheck;
            }
            else
            {
                blockLO.scalars.Clear();
            }

            //Если должны присутствовать присваивания
            if (blockStandard.IsContainAssignments)
            {
                bool assignmentCheck = false;
                for (int a = blockLO.assignments.Count - 1; a >= 0; a--)
                {
                    LO_Assignment assignment = blockLO.assignments[a];

                    //Структура присваивания верна, если его ключ содержится в стандарте и тип значения корректен
                    if (blockStandard.assignments.TryGetValue(
                        assignment.KeyScalar.ValueString, out SO_Assignment assignmentStandard))
                    {
                        assignment.KeyScalar.IsStructureValid = true;
                        assignment.ValueScalar.IsStructureValid = Scalar_CheckValueType(
                            assignmentStandard.valueScalar,
                            assignment.ValueScalar);

                        assignment.IsStructureValid = assignment.ValueScalar.IsStructureValid;
                    }

                    //Если структура невалидна, удаляем
                    if (assignment.IsStructureValid == false)
                    {
                        blockLO.assignments.RemoveAt(a);
                    }
                    else
                    {
                        assignmentCheck = true;
                    }
                }

                foreach (KeyValuePair<string, SO_Assignment> kVP_AssignmentStandard in blockStandard.assignments)
                {
                    if (kVP_AssignmentStandard.Value.isUnique)
                    {
                        blockLO.Assignment_CheckUnique(kVP_AssignmentStandard.Key);
                    }
                }

                check = check || assignmentCheck;
            }
            else
            {
                blockLO.assignments.Clear();
            }

            //Если должны присутствовать блоки
            if (blockStandard.IsContainBlocks)
            {
                bool blockCheck = false;
                for (int a = blockLO.blocks.Count - 1; a >= 0; a--)
                {
                    LO_Block block = blockLO.blocks[a];

                    //Структура блока верна, если его ключ содержится в стандарте и верны внутренние объекты
                    if (blockStandard.blocks.TryGetValue(
                        block.KeyScalar.ValueString, out SO_Block innerBlockStandard))
                    {
                        block.KeyScalar.IsStructureValid = true;
                        block.IsStructureValid = Block_StructureValidation(
                            innerBlockStandard,
                            block);
                    }

                    //Если структура невалидна, удаляем
                    if (block.IsStructureValid == false)
                    {
                        blockLO.blocks.RemoveAt(a);
                    }
                    else
                    {
                        blockCheck = true;
                    }
                }

                foreach(KeyValuePair<string, SO_Block> kVP_BlockStandard in blockStandard.blocks)
                {
                    if (kVP_BlockStandard.Value.isUnique)
                    {
                        blockLO.Block_CheckUnique(kVP_BlockStandard.Key);
                    }
                }

                check = check || blockCheck;
            }
            else
            {
                blockLO.blocks.Clear();
            }

            return check;
        }

        bool Scalar_CheckValueType(
            SO_Scalar standard,
            LO_Scalar scalar)
        {
            if (standard.valueType == ValueType.Bool)
            {
                return bool.TryParse(
                    scalar.ValueString, out _);
            }
            else if (standard.valueType == ValueType.Value)
            {
                return float.TryParse(
                    scalar.ValueString, out _);
            }
            else if (standard.valueType == ValueType.String)
            {
                return scalar.ValueString != string.Empty;
            }
            else
            {
                return false;
            }
        }
#endregion

        #region CodedValues
        void ContentObjectTypes_CodedValuesValidation()
        {
            //Для каждого типа объектов
            foreach (KeyValuePair<string, Dictionary<string, List<LO_Block>>> kVP_COTypeDictionary in scriptCore.contentObjectsNotValidated)
            {
                //Берём стандарт типа объекта
                SO_Block cOTS = scriptCore.ContentObjectTypeStandard_GetObject(kVP_COTypeDictionary.Key);

                //Для каждого кода объекта
                foreach (KeyValuePair<string, List<LO_Block>> kVP_COList in kVP_COTypeDictionary.Value)
                {
                    //Для каждого объекта в списке
                    for (int a = kVP_COList.Value.Count - 1; a >= 0; a--)
                    {
                        //Валидируем кодовые значения
                        kVP_COList.Value[a].IsCodedValuesValid = ContentObject_DefaultCodedValuesValidation(kVP_COList.Value[a])
                            && scriptCore.ContentObject_CodedValuesValidation(
                                kVP_COTypeDictionary.Key, kVP_COList.Value[a]);
                        kVP_COList.Value[a].KeyScalar.IsCodedValuesValid = kVP_COList.Value[a].IsCodedValuesValid;

                        //Если кодовые значения невалидны, выкидываем объект
                        if (kVP_COList.Value[a].IsCodedValuesValid == false)
                        {
#if DEBUG
                            scriptCore.ContentObjectLO_AddRemoved(kVP_COList.Value[a]);
#endif

                            kVP_COList.Value.RemoveAt(a);
                        }
                    }
                }
            }
        }

        bool ContentObject_DefaultCodedValuesValidation(
            LO_Block cOLO)
        {
            //Валидируем режим записи
            if (ContentObjectEntryMode_CodedValuesValidation(cOLO) == false)
            {
                return false;
            }

            return true;
        }

        bool ContentObjectEntryMode_CodedValuesValidation(
            LO_Block cOLO)
        {
            if (cOLO.Assignment_TryGet(
                ScriptCore.assignmentContentObjectEntryMode, out LO_Assignment entryMode))
            {
                //Тип записи валиден, если существует такой код
                entryMode.ValueScalar.IsCodedValuesValid = Enum.TryParse(
                    entryMode.ValueScalar.ValueString, out ContentObjectEntryMode _);
                entryMode.IsCodedValuesValid = entryMode.ValueScalar.IsCodedValuesValid;

                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region ScriptedValues
        void ContentObjectTypes_ScriptedValueValidation()
        {
            //Пока есть объекты на валидацию
            while (scriptCore.contentObjectsNotValidated.Count > 0)
            {
                //Берём коды оставшихся типов объектов
                string[] remainedCOTypeCodes = scriptCore.contentObjectsNotValidated.Keys.ToArray();

                //Для каждого типа объекта
                for (int a = remainedCOTypeCodes.Length - 1; a >= 0; a--)
                {
                    //Берём словарь типа объектов
                    Dictionary<string, List<LO_Block>> cOTypeDictionary = scriptCore.contentObjectsNotValidated[remainedCOTypeCodes[a]];

                    //Берём стандарт типа объекта
                    SO_Block cOTS = scriptCore.ContentObjectTypeStandard_GetObject(remainedCOTypeCodes[a]);

                    //Берём коды оставшихся объектов
                    string[] remainedCOCodes = cOTypeDictionary.Keys.ToArray();

                    //Для каждого кода объекта
                    for (int b = remainedCOCodes.Length - 1; b >= 0; b--)
                    {
                        //Берём список COLO
                        List<LO_Block> cOList = cOTypeDictionary[remainedCOCodes[b]];

                        //Если все элементы валидированы
                        if(COLOList_ScriptedValuesAllValidated(
                            remainedCOTypeCodes[a], cOList))
                        {
                            //Начинаем сборку COLO воедино
                            if(COLOList_CompileValidated(
                                remainedCOTypeCodes[a], cOList))
                            {
                                cOTypeDictionary.Remove(remainedCOCodes[b]);
                            }
                        }
                        //Иначе, если список пуст, удаляем его
                        else if(cOList.Count == 0)
                        {
                            cOTypeDictionary.Remove(remainedCOCodes[b]);
                        }
                    }

                    //Если словарь пуст, удаляем его из словаря
                    if (cOTypeDictionary.Count == 0)
                    {
                        scriptCore.contentObjectsNotValidated.Remove(remainedCOTypeCodes[a]);
                    }
                }
            }
            scriptCore.contentObjectsNotValidated = null;
        }

        bool COLOList_ScriptedValuesAllValidated(
            string cOTypeCode, List<LO_Block> cOList)
        {
            bool isAllCOLOValidated = true;

            //Для каждого COLO в списке
            for(int a = cOList.Count - 1; a >= 0; a--)
            {
                //Если COLO валидируется
                if (ContentObject_DefaultScriptedValuesValidation(cOList[a])
                    && scriptCore.ContentObject_ScriptedValuesValidation(
                        cOTypeCode, cOList[a]))
                {
                    //Если он не окончательно валидирован, отмечаем, что не все COLO валидированы
                    isAllCOLOValidated = isAllCOLOValidated && cOList[a].IsScriptedValuesValid;
                }
                else
                {
                    //Удаляем его и идём дальше
#if DEBUG
                    scriptCore.ContentObjectLO_AddRemoved(cOList[a]);
#endif

                    cOList.RemoveAt(a);
                }
            }

            return isAllCOLOValidated && cOList.Count != 0;
        }

        bool ContentObject_DefaultScriptedValuesValidation(
            LO_Block cOLO)
        {
            //Пропускаем проверку режима записи
            AScriptModule.Assignment_SkipScriptedValues(
                cOLO, ScriptCore.assignmentContentObjectEntryMode);

            return true;
        }

        bool COLOList_CompileValidated(
            string cOTypeCode, List<LO_Block> cOList)
        {
            List<ContentObjectEntryMode> cOEntryModeList = new();

            //Кэшируем режимы записи COLO
            for (int a = 0; a < cOList.Count; a++)
            {
                if (cOList[a].Assignment_TryGet(
                    ScriptCore.assignmentContentObjectEntryMode, out LO_Assignment entryMode))
                {
                    cOEntryModeList.Add((ContentObjectEntryMode)Enum.Parse(
                        typeof(ContentObjectEntryMode),
                        entryMode.ValueScalar.ValueString));
                }
            }

            //Отбираем объект для создания с чистым create
            LO_Block baseCOLO = null;
            for (int a = cOList.Count - 1; a >= 0; a--)
            {
                if (cOEntryModeList[a] == ContentObjectEntryMode.create)
                {
                    baseCOLO = cOList[a];

                    cOList.RemoveAt(a);
                    cOEntryModeList.RemoveAt(a);

                    break;
                }
            }

            //Если нет чистого create, ищем or_create
            if (baseCOLO == null)
            {
                for (int a = cOList.Count - 1; a >= 0; a--)
                {
                    if (cOEntryModeList[a] == ContentObjectEntryMode.replace_or_create
                        || cOEntryModeList[a] == ContentObjectEntryMode.inject_or_create)
                    {
                        baseCOLO = cOList[a];

                        cOList.RemoveAt(a);
                        cOEntryModeList.RemoveAt(a);

                        break;
                    }
                }

                //Если объект всё равно не найден, выходим
                if(baseCOLO == null)
                {
                    return false;
                }
            }

            //Применяем все replace
            for (int a = 0; a < cOList.Count; a++)
            {
                if (cOEntryModeList[a] == ContentObjectEntryMode.replace
                    || cOEntryModeList[a] == ContentObjectEntryMode.replace_or_create)
                {
                    scriptCore.COLO_Replace(
                        cOTypeCode, baseCOLO, cOList[a]);
                }
            }

            //Применяем все inject
            for (int a = 0; a < cOList.Count; a++)
            {
                if (cOEntryModeList[a] == ContentObjectEntryMode.inject
                    || cOEntryModeList[a] == ContentObjectEntryMode.inject_or_create)
                {
                    scriptCore.COLO_Inject(
                        cOTypeCode, baseCOLO, cOList[a]);
                }
            }
            cOList.Clear();
            cOEntryModeList.Clear();

#if DEBUG
            scriptCore.ContentObjectLO_AddRemoved(baseCOLO);
#endif

            scriptCore.ContentObject_AddValidated(
                cOTypeCode, baseCOLO);

            return true;
        }
        #endregion
    }
}
