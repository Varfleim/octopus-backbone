
using GBB.Scripting;

namespace GBB.Core
{
    [System.Serializable]
    internal class DM_SOTemplate_Test : AContentObjectTemplateTTT
    {
        public DM_SOTemplate_Test(
            string selfCode, int selfIndex,
            int assignment,
            D_TestBlock block) : base(selfCode, selfIndex)
        {
            this.assignment = assignment;
            this.block = block;
        }

        public int assignment;
        public D_TestBlock block;

        public override string ToString()
        {
            return SelfCode + '\n' 
                + '\t' + $"{nameof(assignment)}: " + assignment + '\n'
                + "\t" + $"{nameof(block)}:" + '\n'
                + "\t\t" + (block == null ? "" : block.ToString());
        }
    }
}
