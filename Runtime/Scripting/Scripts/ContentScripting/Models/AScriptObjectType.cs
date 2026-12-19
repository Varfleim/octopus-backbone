
namespace GBB.Scripting
{
    public abstract class AScriptObjectType
    {
        public AScriptObjectType(
            int parentModuleIndex,
            int selfIndex)
        {
            this.parentModuleIndex = parentModuleIndex;

            this.selfIndex = selfIndex;
        }

        public int ParentModuleIndex
        {
            get
            {
                return parentModuleIndex;
            }
        }
        protected readonly int parentModuleIndex;

        public int SelfIndex
        {
            get
            {
                return selfIndex;
            }
        }
        protected readonly int selfIndex;
    }
}
