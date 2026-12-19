using System;

using UnityEngine;

namespace GBB.Scripting
{
    [Serializable]
    public sealed class LO_Assignment : ALO_Named
    {
        public LO_Assignment(
            LO_Scalar keyScalar, LO_Scalar valueScalar) : base(keyScalar)
        {
            this.valueScalar = valueScalar;
        }

        public LO_Scalar ValueScalar
        {
            get
            {
                return valueScalar;
            }
        }
        [SerializeField]
        private LO_Scalar valueScalar;

        public override string ToString()
        {
            return KeyScalar.ValueString + " = " + ValueScalar.ValueString;
        }
    }
}
