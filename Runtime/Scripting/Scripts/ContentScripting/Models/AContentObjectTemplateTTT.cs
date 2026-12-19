namespace GBB.Scripting
{
    [System.Serializable]
    public abstract class AContentObjectTemplateTTT
    {
        protected AContentObjectTemplateTTT(
            string selfCode, int selfIndex)
        {
            this.selfCode = selfCode;
            this.selfIndex = selfIndex;
        }

        public string SelfCode
        {
            get
            {
                return selfCode;
            }
        }
        [UnityEngine.SerializeField]
        private string selfCode;

        public int SelfIndex
        {
            get
            {
                return selfIndex;
            }
        }
        [UnityEngine.SerializeField]
        private int selfIndex;
    }
}
