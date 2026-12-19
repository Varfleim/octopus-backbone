
namespace GBB.Scripting
{
    public abstract class AContentObjectTemplate
    {
        public AContentObjectTemplate(
            string selfCode, int selfIndex)
        {
            this.code = selfCode;
            this.index = selfIndex;
        }

        public string Code
        {
            get
            {
                return code;
            }
        }
        private readonly string code;

        public int Index
        {
            get 
            { 
                return index; 
            }
        }
        private readonly int index;
    }
}
