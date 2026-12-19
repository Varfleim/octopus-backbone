using System.Collections.Generic;

using UnityEngine;

namespace GBB.Scripting
{
    internal enum LoadingLineType
    {
        None,
        Scalar,
        Assignment,
        Block,
        BlockEnd
    }

    internal sealed class ContentModules_Data : MonoBehaviour
    {
        public const string contentFolder = "/Content";

        public D_ContentModule[] contentModules = new D_ContentModule[1]
        {
            new(Application.dataPath + "/Data")
        };
    }
}
