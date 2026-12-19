using System;

using UnityEngine;

namespace GBB.Scripting
{
    [Serializable]
    public abstract class ALO_Named : ALoadingObject
    {
        public ALO_Named(
            LO_Scalar keyScalar) : base()
        {
            this.keyScalar = keyScalar;

            //this.keyScalar.IsStructureValid = ScriptCore.Scalar_CheckValueType(
            //    ScriptCore.StringStandard,
            //    keyScalar);
        }

        public LO_Scalar KeyScalar
        {
            get
            {
                return keyScalar;
            }
        }
        [SerializeField]
        private LO_Scalar keyScalar;
    }
}
