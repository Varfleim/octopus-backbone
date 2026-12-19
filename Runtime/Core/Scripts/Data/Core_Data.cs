
using System.Collections.Generic;

using UnityEngine;

namespace GBB.Core
{
    public class Core_Data : MonoBehaviour
    {
        public int Seed
        {
            get
            {
                return seed;
            }
        }
        [SerializeField]
        private int seed;

        internal Dictionary<string, int> testTypeIndexes = new();
        [SerializeField]
        internal DM_SOTemplate_Test[] testTemplateArray;
    }
}
