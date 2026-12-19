
namespace GBB.Core
{
    [System.Serializable]
    public class D_TestBlock
    {
        public D_TestBlock(
            int assignment,
            string parameter)
        {
            this.assignment = assignment;
            this.parameter = parameter;
        }

        public int assignment;
        public string parameter;

        public override string ToString()
        {
            return $"{nameof(assignment)}: " + assignment + '\n'
                + $"{nameof(parameter)}: " + parameter;
        }
    }
}
