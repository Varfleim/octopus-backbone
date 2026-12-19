using System;

using UnityEngine;

namespace GBB.Scripting
{
    [Serializable]
    public sealed class LO_Scalar : ALoadingObject
    {
        public LO_Scalar(
            string valueString) : base()
        {
            this.valueString = valueString;
        }

        public string ValueString
        {
            get
            {
                return valueString;
            }
        }
        [SerializeField]
        private string valueString;
    }
}
