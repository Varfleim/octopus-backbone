
using System;
using System.Collections.Generic;

using UnityEngine;

namespace GBB
{
    public enum SystemWeight
    {
        StartSystemWeight = 1,
        PreSystemWeight = 2,
        SystemWeight = 3,
        PostSystemWeight = 4,
        EndSystemWeight = 5
    }

    [Serializable]
    internal sealed class SystemsList
    {
        public SystemsList()
        {
            systems = new();
        }

        [SerializeField]
        public List<ASystem> systems;
    }
}
