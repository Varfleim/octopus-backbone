
using UnityEngine;

namespace GBB
{
    public abstract class AGameSubmodule : MonoBehaviour
    {
        public int SubmoduleIndex
        {
            get
            {
                return submoduleIndex;
            }
        }
        private int submoduleIndex;

        public void Submodule_Initialization(
            int submoduleIndex)
        {
            this.submoduleIndex = submoduleIndex;
        }

        public virtual void Aspects_Add(AHierarchyAspect parentAspect)
        {

        }

        public abstract void Systems_Add(GameStartup startup);

        public abstract void Data_Inject(GameStartup startup);

        protected T System_New<T>(
            SystemWeight systemWeight) where T : ASystem, new()
        {
            T system = new();

            system.systemWeight = systemWeight;
            system.fullName = SubmoduleIndex + " | " + (int)system.systemWeight + " | " + system.GetType().ToString();

            system.systemSubmodule = this;
            system.systemSubmoduleIndex = SubmoduleIndex;

            return system;
        }
    }
}
