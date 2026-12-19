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
        public bool DataGetter_CodedValuesValidation(
            LO_Scalar dataGetterLO, string prevScopeTypeCode)
        {
            //Получаем цепочку кодов
            Queue<string> dGCodesChain = DataGetterString_GetCodesChain(dataGetterLO.ValueString);

            dataGetterLO.IsCodedValuesValid = DataGetter_CodesChainValidation(prevScopeTypeCode, dGCodesChain);

            return dataGetterLO.IsCodedValuesValid;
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

        internal Dictionary<string, Dictionary<string, List<LO_Block>>> contentObjectsNotValidated;
        internal Dictionary<string, Dictionary<string, LO_Block>> contentObjectsValidated = new();
        [SerializeField]
        internal List<LO_Block> blocks;

        internal void ContentObjects_InitNotValidatedDictionaries()
        {
            contentObjectsNotValidated = new();

            for (int a = 0; a < contentObjectTypeCodes.Length; a++)
            {
                contentObjectsNotValidated.Add(
                    contentObjectTypeCodes[a], new());
            }
        }
        
        internal void ContentObject_AddReaded(
            string cOTypeCode, LO_Block cOLO)
        {
            if (contentObjectsNotValidated[cOTypeCode].ContainsKey(cOLO.KeyScalar.ValueString) == false)
            {
                contentObjectsNotValidated[cOTypeCode].Add(
                    cOLO.KeyScalar.ValueString,
                    new());
            }

            contentObjectsNotValidated[cOTypeCode][cOLO.KeyScalar.ValueString].Add(cOLO);
        }

        internal void ContentObjects_InitValidatedDictionaries()
        {
            contentObjectsValidated = new();

            for (int a = 0; a < contentObjectTypeCodes.Length; a++)
            {
                contentObjectsValidated.Add(
                    contentObjectTypeCodes[a], new());
            }
        }

        internal void ContentObject_AddValidated(
            string cOTypeCode, LO_Block cOLO)
        {
            contentObjectsValidated[cOTypeCode].Add(cOLO.KeyScalar.ValueString, cOLO);
        }

        internal bool ContentObject_CodedValuesValidation(
            string cOTypeCode, LO_Block cOLO)
        {
            return modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].ContentObject_CodedValuesValidation(
                cOTypeCode, cOLO);
        }

        internal bool ContentObject_IsValidating(
            string cOTypeCode, string cOCode)
        {
            if (contentObjectsNotValidated.TryGetValue(
                cOTypeCode, out Dictionary<string, List<LO_Block>> cOTypeDictionary))
            {
                return cOTypeDictionary.ContainsKey(cOCode);
            }
            else
            {
                return false;
            }
        }

        internal bool ContentObject_ScriptedValuesValidation(
            string cOTypeCode, LO_Block cOLO)
        {
            return modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].ContentObject_ScriptedValuesValidation(
                cOTypeCode, cOLO);
        }

        internal void COLO_Replace(
            string cOTypeCode, LO_Block baseCOLO, LO_Block replaceCOLO)
        {
            modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].COLO_Replace(
                cOTypeCode, baseCOLO, replaceCOLO);
        }

        internal void COLO_Inject(
            string cOTypeCode, LO_Block baseCOLO, LO_Block injectCOLO)
        {
            modules[contentObjectTypes[cOTypeCode].ParentModuleIndex].COLO_Inject(
                cOTypeCode, baseCOLO, injectCOLO);
        }

        internal bool ContentObject_IsValidated(
            string cOTypeCode, string cOCode)
        {
            return contentObjectsValidated[cOTypeCode].ContainsKey(cOCode);
        }

        internal void ContentObjectLO_AddRemoved(
            LO_Block cOLO)
        {
            blocks.Add(cOLO);
            blocks[^1].Serialize();

            Debug.LogError(
                blocks[^1].KeyScalar.ValueString
                + " | " + blocks.Count);
        }
        #endregion
    }
}
