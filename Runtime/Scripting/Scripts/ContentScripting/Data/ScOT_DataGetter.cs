using System.Collections.Generic;

namespace GBB.Scripting
{
    internal sealed class ScOT_DataGetter : AScriptObjectType
    {
        public ScOT_DataGetter(
            int parentModuleIndex,
            int selfIndex,
            DataValueType selfValueType) : base(
                parentModuleIndex,
                selfIndex)
        {
            this.selfValueType = selfValueType;
        }

        public DataValueType SelfValueType
        {
            get
            {
                return selfValueType;
            }
        }
        readonly DataValueType selfValueType;

        public HashSet<string> FromScopes
        {
            get
            {
                return fromScopes;
            }
            set
            {
                fromScopes = value;
            }
        }
        private HashSet<string> fromScopes;
    }
}
