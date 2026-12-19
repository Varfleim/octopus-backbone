
using System;

using UnityEngine;

using Leopotam.EcsProto;

namespace GBB
{
    [Serializable]
    public class ASystem : IProtoSystem, IComparable<ASystem>
    {
        [SerializeField]
        internal string fullName;
        [SerializeField]
        internal SystemWeight systemWeight;

        [SerializeField]
        internal AGameSubmodule systemSubmodule;
        [SerializeField]
        internal int systemsGroupIndex;
        [SerializeField]
        internal int systemSubmoduleIndex;

        protected void Time_Start_Print()
        {
            Debug.LogWarning(
                fullName
                + "\nSystem Start " + DateTime.Now.ToString("hh:mm:ss:fff"));
        }

        protected void Time_End_Print()
        {
            Debug.LogWarning(
                fullName
                + "\nSystem End " + DateTime.Now.ToString("hh:mm:ss:fff"));
        }

        public int CompareTo(ASystem other)
        {
            if (other == null)
            {
                return 1;
            }
            else
            {
                if (systemWeight > other.systemWeight)
                {
                    return 1;
                }
                else if (systemWeight < other.systemWeight)
                {
                    return -1;
                }
                else
                {
                    return systemSubmoduleIndex.CompareTo(other.systemSubmoduleIndex);
                }
            }
        }
    }
}
