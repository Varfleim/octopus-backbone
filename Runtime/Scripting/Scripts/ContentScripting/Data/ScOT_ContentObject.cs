namespace GBB.Scripting
{
    internal sealed class ScOType_ContentObject : AScriptObjectType
    {
        public ScOType_ContentObject(
            int parentModuleIndex,
            int selfIndex) : base(
                parentModuleIndex,
                selfIndex)
        {

        }

        public string Scope
        {
            get
            {
                return scope;
            }
            set
            {
                scope = value;
            }
        }
        private string scope;
    }
}
