
using System;
using System.Collections.Generic;

namespace GBB.Scripting
{
    internal class D_ContentModule
    {
        public D_ContentModule(
            string selfPath)
        {
            this.selfPath = selfPath;
        }

        public readonly string selfPath;
        public Dictionary<string, string> contentObjectTypeFolders = new();
    }
}
