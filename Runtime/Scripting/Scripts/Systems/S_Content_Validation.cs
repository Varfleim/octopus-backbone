
using GBB.Scripting;

using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

using System;
using System.Collections.Generic;

using UnityEngine;

namespace GBB.Scripting
{
    internal sealed class S_Content_Validation : ASystem, IProtoInitSystem
    {
        [DI] ScriptCore scriptCore;

        public void Init(IProtoSystems systems)
        {
            //Инициализируем словари для валидированных объектов
            scriptCore.ContentObjects_InitValidationDictionaries();

#if DEBUG
            scriptCore.blocks = new();
#endif
            //Валидирум COTypes
            COTypes_Validation();
        }

        void COTypes_Validation()
        {
            //Для каждого COType
            foreach(KeyValuePair<string, Dictionary<string, List<LO_Block>>> kVP_COTypeDictionary in scriptCore.contentObjectsNotCompilated)
            {
                //Берём стандарт типа объекта
                SO_Block cOTS = scriptCore.ContentObjectTypeStandard_GetObject(kVP_COTypeDictionary.Key);

                //Для каждого COCode
                foreach(KeyValuePair<string, List<LO_Block>> kVP_COLOList in kVP_COTypeDictionary.Value)
                {
                    //Если COLOList проходит первичную валидацию
                    if(COLOList_PrimaryValidation(
                        kVP_COTypeDictionary.Key, cOTS,
                        kVP_COLOList.Value, out LO_Block compilatedCOLO))
                    {
                        //Записываем его в словарь скомпилированных
                        scriptCore.ContentObject_AddCompilated(
                            kVP_COTypeDictionary.Key, compilatedCOLO);
                    }
                }
            }
            scriptCore.contentObjectsNotCompilated = null;

            //Для каждого COType
            foreach(KeyValuePair<string, Dictionary<string, LO_Block>> kVP_COTypeDictionary in scriptCore.contentObjectsCompilated)
            {
                //Для каждого COCode
                foreach(KeyValuePair<string, LO_Block> kVP_COLO in kVP_COTypeDictionary.Value)
                {
                    //Если COLO проходит вторичную валидацию
                    if(COLO_SecondaryValidation(
                        kVP_COTypeDictionary.Key,
                        kVP_COLO.Value))
                    {
                        //Записываем его в словарь валидированных
                        scriptCore.ContentObject_AddValidated(
                            kVP_COTypeDictionary.Key, kVP_COLO.Value);
                    }
                }
            }
            scriptCore.contentObjectsCompilated = null;
        }

        #region Primary
        bool COLOList_PrimaryValidation(
            string cOTypeCode, SO_Block cOTS,
            List<LO_Block> cOLOList, out LO_Block compilatedCOLO)
        {
            //Валидируем структуру всех COLO
            for(int a = cOLOList.Count - 1; a >= 0; a--)
            {
                //Если COLO невалиден
                if (Block_StructureValidation(
                    cOTS, 
                    cOLOList[a]) == false)
                {
#if DEBUG
                    scriptCore.ContentObjectLO_AddRemoved(cOLOList[a]);
#endif

                    cOLOList.RemoveAt(a);
                }
            }

            if(cOLOList.Count == 0)
            {
                compilatedCOLO = null;
                return false;
            }

            //Возвращаем результат компиляции
            return COLOList_Compilation(
                cOTypeCode,
                cOLOList, out compilatedCOLO);
        }

        bool Block_StructureValidation(
            SO_Block blockStandard,
            LO_Block blockLO)
        {
            bool check = false;

            //Если должны присутствовать скаляры
            if (blockStandard.IsContainScalars)
            {
                SO_Scalar scalarStandard = blockStandard.scalars;

                for (int a = blockLO.scalars.Count - 1; a >= 0; a--)
                {
                    //Если скаляр невалиден, удаляем его
                    if(Scalar_CheckValueType(
                        scalarStandard, 
                        blockLO.scalars[a]) == false)
                    {
                        blockLO.scalars.RemoveAt(a);
                    }
                    else
                    {
                        check = true;
                    }
                }
            }
            else
            {
                blockLO.scalars.Clear();
            }

            //Если должны присутствовать присваивания
            if (blockStandard.IsContainAssignments)
            {
                for(int a = blockLO.assignments.Count - 1; a >= 0; a--)
                {
                    LO_Assignment assignment = blockLO.assignments[a];

                    //Присваивание валидно, если его ключ содержится в стандарте и тип значения корректен
                    if (blockStandard.assignments.TryGetValue(
                        assignment.KeyScalar.ValueString, out SO_Assignment assignmentStandard) == false
                        || Scalar_CheckValueType(
                            assignmentStandard.valueScalar,
                            assignment.ValueScalar) == false)
                    {
                        blockLO.assignments.RemoveAt(a);
                    }
                    else
                    {
                        check = true;
                    }
                }

                //Проверяем уникальность
                foreach (KeyValuePair<string, SO_Assignment> kVP_AssignmentStandard in blockStandard.assignments)
                {
                    if (kVP_AssignmentStandard.Value.isUnique)
                    {
                        blockLO.Assignment_CheckUnique(kVP_AssignmentStandard.Key);
                    }
                }
            }
            else
            {
                blockLO.assignments.Clear();
            }

            //Если должны присутствовать блоки
            if (blockStandard.IsContainBlocks)
            {
                for(int a = blockLO.blocks.Count - 1; a >= 0; a--)
                {
                    LO_Block block = blockLO.blocks[a];

                    //Блок валиден, если его ключ содержится в стандарте и содержимое проходит валидацию
                    if(blockStandard.blocks.TryGetValue(
                        block.KeyScalar.ValueString, out SO_Block innerBlockStandard) == false
                        || Block_StructureValidation(
                            innerBlockStandard,
                            block) == false)
                    {
                        blockLO.blocks.RemoveAt(a);
                    }
                    else
                    {
                        check = true;
                    }
                }

                //Проверяем уникальность
                foreach(KeyValuePair<string, SO_Block> kVP_BlockStandard in blockStandard.blocks)
                {
                    if (kVP_BlockStandard.Value.isUnique)
                    {
                        blockLO.Block_CheckUnique(kVP_BlockStandard.Key);
                    }
                }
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

        bool COLOList_Compilation(
            string cOTypeCode,
            List<LO_Block> cOLOList, out LO_Block baseCOLO)
        {
            List<ContentObjectEntryMode> cOLOEntryModeList = new();

            //Кэшируем режимы записи COLO
            for (int a = cOLOList.Count - 1; a >= 0; a--)
            {
                if (COLO_EntryModeValidation(
                    cOLOList[a], out ContentObjectEntryMode entryMode))
                {
                    cOLOEntryModeList.Add(entryMode);
                }
                else
                {
                    cOLOList.RemoveAt(a);
                }
            }
            cOLOEntryModeList.Reverse();

            //Отбираем для создания CO с чистым create
            baseCOLO = null;
            for (int a = cOLOList.Count - 1; a >= 0; a--)
            {
                if (cOLOEntryModeList[a] == ContentObjectEntryMode.create)
                {
                    //Если базовый COLO ещё не найден
                    if (baseCOLO == null)
                    {
                        baseCOLO = cOLOList[a];
                    }

                    cOLOList.RemoveAt(a);
                    cOLOEntryModeList.RemoveAt(a);
                }
            }

            //Если нет чистого create, ищем or_create
            if (baseCOLO == null)
            {
                for (int a = cOLOList.Count - 1; a >= 0; a--)
                {
                    if (cOLOEntryModeList[a] == ContentObjectEntryMode.replace_or_create
                        || cOLOEntryModeList[a] == ContentObjectEntryMode.inject_or_create)
                    {
                        baseCOLO = cOLOList[a];

                        cOLOList.RemoveAt(a);
                        cOLOEntryModeList.RemoveAt(a);

                        break;
                    }
                }

                //Если объект всё равно не найден, выходим
                if (baseCOLO == null)
                {
                    return false;
                }
            }

            //Применяем все replace
            for (int a = cOLOList.Count - 1; a >= 0; a--)
            {
                if (cOLOEntryModeList[a] == ContentObjectEntryMode.replace
                    || cOLOEntryModeList[a] == ContentObjectEntryMode.replace_or_create)
                {
                    scriptCore.COLO_Replace(
                        cOTypeCode, baseCOLO, cOLOList[a]);

                    cOLOList.RemoveAt(a);
                    cOLOEntryModeList.RemoveAt(a);
                }
            }

            //Применяем все inject
            for (int a = cOLOList.Count - 1; a >= 0; a--)
            {
                if (cOLOEntryModeList[a] == ContentObjectEntryMode.inject
                    || cOLOEntryModeList[a] == ContentObjectEntryMode.inject_or_create)
                {
                    scriptCore.COLO_Inject(
                        cOTypeCode, baseCOLO, cOLOList[a]);

                    cOLOList.RemoveAt(a);
                    cOLOEntryModeList.RemoveAt(a);
                }
            }

            if (cOLOList.Count != 0)
            {
                Debug.LogError("!");
            }

#if DEBUG
            scriptCore.ContentObjectLO_AddRemoved(baseCOLO);
#endif

            return true;
        }

        bool COLO_EntryModeValidation(
            LO_Block cOLO,
            out ContentObjectEntryMode entryMode)
        {
            if (cOLO.Assignment_TryGet(
                ScriptCore.assignmentContentObjectEntryMode, out LO_Assignment entryModeAssignment))
            {
                return Enum.TryParse(
                    entryModeAssignment.ValueScalar.ValueString, out entryMode);
            }
            else
            {
                entryMode = ContentObjectEntryMode.error;
                return false;
            }
        }
        #endregion

        #region Secondary
        bool COLO_SecondaryValidation(
            string cOTypeCode,
            LO_Block cOLO)
        {
            return scriptCore.COLO_SecondaryValidation(
                cOTypeCode,
                cOLO);
        }
        #endregion
    }
}
