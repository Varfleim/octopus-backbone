using System;

using UnityEngine;

namespace GBB.Scripting
{
    [Serializable]
    public abstract class ALoadingObject
    {
        public ALoadingObject()
        {
            isStructureValid = false;
            isCodedValuesValid = false;
            isScriptedValuesValid = false;
        }

        public bool IsStructureValid
        {
            get
            {
                return isStructureValid;
            }
            set
            {
                isStructureValid = value;
            }
        }
        [SerializeField]
        private bool isStructureValid;

        public bool IsCodedValuesValid
        {
            get
            {
                return isCodedValuesValid;
            }
            set
            {
                isCodedValuesValid = value;
            }
        }
        [SerializeField]
        private bool isCodedValuesValid;

        public bool IsScriptedValuesValid
        {
            get
            {
                return isScriptedValuesValid;
            }
            set
            {
                isScriptedValuesValid = value;
            }
        }
        [SerializeField]
        private bool isScriptedValuesValid;

        public override string ToString()
        {
            return "";
        }
    }
}
