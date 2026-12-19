
using System;
using System.Collections.Generic;

using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

using GBB.Scripting;

namespace GBB.Core
{
    public sealed class ScriptModule_Core : AScriptModule
    {
        internal Core_Data core_Data;

        #region DataGetter
        protected override ref string[] DataGetterTypeCodes
        {
            get
            {
                return ref dataGetterTypeCodes;
            }
        }
        string[] dataGetterTypeCodes =
        {
            //dGTypeRootEntity
        };
        
        const string dGTypeRootEntity = "root";
        const DataValueType dGTypeRootEntityValueType = DataValueType.Scope;

        protected override DataValueType DataGetterType_GetValueType(
            string dGTypeCode)
        {
            //Возвращаем тип соответственно коду
            if (dGTypeCode == dGTypeRootEntity)
            {
                return dGTypeRootEntityValueType;
            }
            else
            {
                return base.DataGetterType_GetValueType(dGTypeCode);
            }
        }

        [Obsolete]
        protected override void DataGetterType_Init(
            string dGTypeCode, out DataValueType valueType)
        {
            //Инициализируем тип соответственно коду
            if(dGTypeCode == dGTypeRootEntity)
            {
                valueType = dGTypeRootEntityValueType;
            }
            else
            {
                base.DataGetterType_Init(dGTypeCode, out valueType);
            }
        }

        protected override bool DataGetter_Entity_GetObject(
            string dGTypeCode, ADM_DataValueTyped<ProtoEntity> previousDG,
            out ADM_DataValueTyped<ProtoEntity> currentDG)
        {
            //Возвращаем вычислитель соответственно коду
            if(dGTypeCode == dGTypeRootEntity)
            {
                currentDG = new DG_RootEntity(previousDG);

                return true;
            }
            else
            {
                return base.DataGetter_Entity_GetObject(
                    dGTypeCode, previousDG,
                    out currentDG);
            }
        }
        #endregion

        #region List
        protected override ref string[] ListPrefixCodes
        {
            get
            {
                return ref listPrefixCodes;
            }
        }
        string[] listPrefixCodes =
        {
            listPrefixAll
        };

        const string listPrefixAll = "all_";

        protected override void ListPrefix_Init<TEntityType>(
            string listPrefixCode) where TEntityType : struct
        {
            ProtoIt it;

            //Инициализируем префикс соответственно коду
            if(listPrefixCode == listPrefixAll)
            {
                it = new(It.Inc<TEntityType>());
                it.Init(world);
                DM_List_All<TEntityType>.Init(it);
            }
            else
            {
                base.ListPrefix_Init<TEntityType>(listPrefixCode);
            }
        }

        protected override bool DataGetter_List_GetPrefixObject<TEntityType>(
            string listPrefixCode, ADM_DataValueTyped<ProtoEntity> previousDG, 
            out ADM_DataValueTyped<List<ProtoEntity>> list) where TEntityType : struct
        {
            //Возвращаем префикс списка соответственно коду
            if(listPrefixCode == listPrefixAll)
            {
                list = new DM_List_All<TEntityType>(previousDG);

                return true;
            }
            else
            {
                return base.DataGetter_List_GetPrefixObject<TEntityType>(
                    listPrefixCode, previousDG, 
                    out list);
            }
        }
        #endregion

        #region ContentObjectType
        protected override ref string[] ContentObjectTypeCodes
        {
            get
            {
                return ref contentObjectTypeCodes;
            }
        }
        string[] contentObjectTypeCodes =
        {
            cOTypeTest
        };

        const string cOTypeTest = "test";
        SO_Block cOTSTest;

        protected override string ContentObjectType_GetScopeType(
            string cOTypeCode)
        {
            if(cOTypeCode == cOTypeTest)
            {
                return ScriptCore.scopeTypeNone;
            }
            else
            {
                return base.ContentObjectType_GetScopeType(cOTypeCode);
            }
        }

        protected override void ContentObjectTypeStandard_Init(
            string cOTypeCode)
        {
            //Инициализируем стандарт соответственно коду
            if(cOTypeCode == cOTypeTest)
            {
                ContentObjectTypeStandard_Test_Init();
            }
            else
            {
                base.ContentObjectTypeStandard_Init(cOTypeCode);
            }
        }

        protected override SO_Block ContentObjectTypeStandard_GetObject(
            string cOTypeCode)
        {
            //Возвращаем стандарт соответственно коду
            if(cOTypeCode == cOTypeTest)
            {
                return cOTSTest;
            }
            else
            {
                return base.ContentObjectTypeStandard_GetObject(cOTypeCode);
            }
        }

        protected override bool ContentObject_CodedValuesValidation(
            string cOTypeCode, LO_Block cOLO)
        {
            switch (cOTypeCode)
            {
                case cOTypeTest:
                    UnityEngine.Debug.LogWarning("!");
                    return base.ContentObject_CodedValuesValidation(
                        cOTypeCode, cOLO);
                default:
                    return base.ContentObject_CodedValuesValidation(
                        cOTypeCode, cOLO);
            }
        }

        protected override bool ContentObject_ScriptedValuesValidation(
            string cOTypeCode, LO_Block cOLO)
        {
            switch (cOTypeCode)
            {
                case cOTypeTest:
                    UnityEngine.Debug.LogWarning("!");
                    return base.ContentObject_ScriptedValuesValidation(
                        cOTypeCode, cOLO);
                default:
                    return base.ContentObject_ScriptedValuesValidation(
                        cOTypeCode, cOLO);
            }
        }

        protected override void LoadingList_Init(
            string cOTypeCode)
        {
            switch (cOTypeCode)
            {
                case cOTypeTest:
                    UnityEngine.Debug.LogWarning("!");
                    break;
                default:
                    base.LoadingList_Init(cOTypeCode);
                    break;

            }
        }

        protected override void ContentObject_Loading(
            string cOTypeCode, LO_Block cOLO)
        {
            switch (cOTypeCode)
            {
                case cOTypeTest:
                    UnityEngine.Debug.LogWarning("!");
                    break;
                default:
                    base.ContentObject_Loading(
                        cOTypeCode, cOLO);
                    break;

            }
        }

        protected override void ContentList_Init(
            string cOTypeCode)
        {
            switch (cOTypeCode)
            {
                case cOTypeTest:
                    UnityEngine.Debug.LogWarning("!");
                    break;
                default:
                    base.ContentList_Init(cOTypeCode);
                    break;

            }
        }

        protected override void ScriptedObjectTemplates_Load(
            string sOTypeCode, List<Tuple<string, string>> sOTemplates)
        {
            //Загружаем соответствующий тип сущностей из строки
            if (sOTypeCode == cOTypeTest)
            {
                ScriptedObjectTemplates_Test_Load(sOTemplates);
            }
        }

        protected override bool ScriptedObject_GetIndex(
            string scriptedObjectTypeCode,
            string scriptedObjectCode,
            out int scriptedObjectIndex)
        {
            //Возвращаем индекс скриптового объекта соответственно типу
            if (scriptedObjectTypeCode == cOTypeTest
                && core_Data.testTypeIndexes.TryGetValue(scriptedObjectCode, out scriptedObjectIndex))
            {
                return true;
            }
            else
            {
                return base.ScriptedObject_GetIndex(
                    scriptedObjectTypeCode,
                    scriptedObjectCode,
                    out scriptedObjectIndex);
            }
        }

        #region Test
        const string blockTestBlock = "block";
        const string assignmentTestAssignment = "assignment";
        const DataValueType assignmentTestAssignmentVT = DataValueType.Value;

        const string assignmentBlockParameter = "parameter";
        const DataValueType assignmentBlockParameterVT = DataValueType.String;

        void ContentObjectTypeStandard_Test_Init()
        {
            //Формируем словарь присвоений, содержащихся в блоке
            Dictionary<string, SO_Assignment> assignments = new()
            {
                { assignmentTestAssignment, new(
                    true, new SO_Scalar(ScriptCore.BoolStandard)) }
            };

            //Формируем словари внутреннего блока
            Dictionary<string, SO_Assignment> blockAssignments = new()
            {
                { assignmentBlockParameter, new(
                    true, new SO_Scalar(ScriptCore.StringStandard)) }
            };

            //Формируем словарь блоков, содержащихся в блоке
            Dictionary<string, SO_Block> blocks = new()
            {
                { blockTestBlock, new(
                    true,
                    null, blockAssignments, new()) }
            };

            cOTSTest = ContentObjectTypeStandard_New(
                null, assignments, blocks);
        }

        void COType_Test_ValueValidation(
            LO_Block cOLO)
        {
            //Для каждого элемента списка
            //for (int a = 0; a < block.listElements.Count; a++)
            //{
            //    //Проверяем валидность значения
            //    listElements.ValueValidation(
            //        block.listElements[a], rootScopeTypeCode);
            //}

            ////Для каждого блока
            //foreach (KeyValuePair<string, LO_Block> kVP_Block in block.blocks)
            //{
            //    //Проверяем валидность значений
            //    blocks[kVP_Block.Key].ValueValidation(
            //        kVP_Block.Value, rootScopeTypeCode);
            //}
        }

        void ScriptedObjectTemplates_Test_Load(
            List<Tuple<string, string>> sOTemplates)
        {
            //Создаём список для готовых шаблонов
            List<DM_SOTemplate_Test> templates = new(sOTemplates.Count);

            //Загружаем шаблоны и заносим их в список
            for(int a = 0; a < sOTemplates.Count; a++)
            {
                templates.Add(TestTemplates_Load(
                    sOTemplates[a].Item1, sOTemplates[a].Item2));
            }

            core_Data.testTemplateArray = templates.ToArray();
        }

        DM_SOTemplate_Test TestTemplates_Load(
            string sOTemplateCode, string sOTemplateStr)
        {
            //Получаем список параметров
            List<Tuple<string, string>> parameters = ScriptCore.ScriptedObjectList_Split(sOTemplateStr);

            //Создаём переменные для параметров
            int assignment = 0;
            D_TestBlock block = null;

            //Для каждого параметра
            for(int a = 0; a < parameters.Count; a++)
            {
                //Заполняем соответствующие переменные
                if (parameters[a].Item1 == assignmentTestAssignment)
                {
                    //Пытаемся преобразовать значение
                    int.TryParse(
                        parameters[a].Item2, out assignment);
                }
                else if (parameters[a].Item1 == blockTestBlock)
                {
                    //Получаем список параметров блока
                    List<Tuple<string, string>> blockParameters = ScriptCore.ScriptedObjectList_Split(parameters[a].Item2);

                    //Создаём переменные для параметров
                    int blockAssignment = 0;
                    string blockParameter = "";

                    //Для каждого параметра
                    for (int b = 0; b < blockParameters.Count; b++)
                    {
                        //Заполняем соответствующие переменные
                        if (blockParameters[b].Item1 == assignmentTestAssignment)
                        {
                            //Пытаемся преобразовать значение 
                            int.TryParse(
                                blockParameters[b].Item2, out blockAssignment);
                        }
                        else if (blockParameters[b].Item1 == assignmentBlockParameter)
                        {
                            blockParameter = blockParameters[b].Item2;
                        }
                    }

                    block = new(
                        blockAssignment,
                        blockParameter);
                }
            }

            core_Data.testTypeIndexes.Add(
                sOTemplateCode, core_Data.testTypeIndexes.Count);

            return new DM_SOTemplate_Test(
                sOTemplateCode, core_Data.testTypeIndexes[sOTemplateCode],
                assignment,
                block);
        }
        #endregion
        #endregion
    }
}
