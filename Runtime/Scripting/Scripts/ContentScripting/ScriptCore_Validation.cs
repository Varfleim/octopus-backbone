using System;
using System.Collections.Generic;

using Unity.Plastic.Newtonsoft.Json.Bson;

using UnityEngine;

namespace GBB.Scripting
{
    public partial class ScriptCore
    {
        #region Main
        public static SO_Scalar BoolStandard
        {
            get
            {
                return boolStandard;
            }
        }
        private readonly static SO_Scalar boolStandard = new(ValueType.Bool);
        public static SO_Scalar ValueStandard
        {
            get
            {
                return valueStandard;
            }
        }
        private readonly static SO_Scalar valueStandard = new(ValueType.Value);
        public static SO_Scalar StringStandard
        {
            get
            {
                return stringStandard;
            }
        }
        private readonly static SO_Scalar stringStandard = new(ValueType.String);
        #endregion

        #region DataGetter
        public bool DataGetter_Validation(
            LO_Scalar dataGetterLO, string prevScopeTypeCode)
        {
            //Получаем цепочку кодов
            Queue<string> dGCodesChain = DataGetterString_GetCodesChain(dataGetterLO.ValueString);

            return DataGetter_CodesChainValidation(prevScopeTypeCode, dGCodesChain);
        }

        bool DataGetter_CodesChainValidation(
            string prevScopeTypeCode,
            Queue<string> dGCodesChain)
        {
            string dGTypeCode = dGCodesChain.Dequeue();

            //Если такой тип вычислителя существует
            if (dataGetterTypes.TryGetValue(
                dGTypeCode, out ScOT_DataGetter dGType))
            {
                //Если в список исходных областей входит предыдущая
                if (dGType.FromScopes.Contains(prevScopeTypeCode))
                {
                    //Если тип вычислителя - область и очередь не пуста
                    if (dGType.SelfValueType == DataValueType.Scope
                        && dGCodesChain.Count != 0)
                    {
                        //Определяем тип текущей области
                        string curScopeTypeCode = modules[dGType.ParentModuleIndex].DataGetterType_Scope_GetScopeType(dGTypeCode); 

                        return DataGetter_CodesChainValidation(
                            curScopeTypeCode, 
                            dGCodesChain);
                    }
                    else
                    {
                        return dGCodesChain.Count == 0;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Selection

        #endregion

        #region ContentObject
        internal static SO_Assignment AssignmentEntryModeStandard
        {
            get
            {
                return new(true, new SO_Scalar(StringStandard));
            }
        }

        internal Dictionary<string, Dictionary<string, List<LO_Block>>> contentObjectsNotCompilated;
        internal Dictionary<string, Dictionary<string, LO_Block>> contentObjectsCompilated;
        internal Dictionary<string, Dictionary<string, LO_Block>> contentObjectsValidated;
        [SerializeField]
        internal List<LO_Block> blocks;

        internal void ContentObjects_InitNotCompilatedDictionaries()
        {
            contentObjectsNotCompilated = new();

            for (int a = 0; a < contentObjectTypeCodes.Length; a++)
            {
                contentObjectsNotCompilated.Add(
                    contentObjectTypeCodes[a], new());
            }
        }
        
        internal void ContentObject_AddReaded(
            string cOTypeCode, 
            LO_Block cOLO)
        {
            if (contentObjectsNotCompilated[cOTypeCode].ContainsKey(cOLO.KeyScalar.ValueString) == false)
            {
                contentObjectsNotCompilated[cOTypeCode].Add(
                    cOLO.KeyScalar.ValueString,
                    new());
            }

            contentObjectsNotCompilated[cOTypeCode][cOLO.KeyScalar.ValueString].Add(cOLO);
        }

        internal void ContentObjects_InitValidationDictionaries()
        {
            contentObjectsCompilated = new();
            contentObjectsValidated = new();

            for (int a = 0; a < contentObjectTypeCodes.Length; a++)
            {
                contentObjectsCompilated.Add(
                    contentObjectTypeCodes[a], new());
                contentObjectsValidated.Add(
                    contentObjectTypeCodes[a], new());
            }
        }

        internal void COLO_Replace(
            string cOTypeCode,
            LO_Block baseCOLO, LO_Block replaceCOLO)
        {
            modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].COLO_Replace(
                cOTypeCode,
                baseCOLO, replaceCOLO);
        }

        internal void COLO_Inject(
            string cOTypeCode,
            LO_Block baseCOLO, LO_Block injectCOLO)
        {
            modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].COLO_Inject(
                cOTypeCode,
                baseCOLO, injectCOLO);
        }

        internal void ContentObject_AddCompilated(
            string cOTypeCode, 
            LO_Block cOLO)
        {
            contentObjectsCompilated[cOTypeCode].Add(
                cOLO.KeyScalar.ValueString, cOLO);
        }

        internal bool COLO_SecondaryValidation(
            string cOTypeCode,
            LO_Block cOLO)
        {
            return modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].COLO_SecondaryValidation(
                cOTypeCode,
                cOLO);
        }

        internal void ContentObject_AddValidated(
            string cOTypeCode, 
            LO_Block cOLO)
        {
            contentObjectsValidated[cOTypeCode].Add(
                cOLO.KeyScalar.ValueString, cOLO);
        }

        internal bool ContentObject_IsValidating(
            string cOTypeCode, string cOCode)
        {
            return contentObjectsCompilated[cOTypeCode].ContainsKey(cOCode);
        }

        internal bool ContentObject_IsValidated(
            string cOTypeCode, 
            string cOCode)
        {
            return contentObjectsValidated[cOTypeCode].ContainsKey(cOCode);
        }

        internal void ContentObjectLO_AddRemoved(
            LO_Block cOLO)
        {
            blocks.Add(cOLO);

            Debug.LogError(
                blocks[^1].KeyScalar.ValueString
                + " | " + blocks.Count);
        }
        #endregion
    }
}
