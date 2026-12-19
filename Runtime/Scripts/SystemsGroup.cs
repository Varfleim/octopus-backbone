
using System;
using System.Collections.Generic;

using UnityEngine;

using Leopotam.EcsProto;

namespace GBB
{
    public enum SystemsGroups
    {
        Init = 0,
        Frame = 1,
        FrameRender = 2,
        Tick = 3,
        TickRender = 4
    }

    [Serializable]
    internal sealed class SystemsGroup
    {
        [SerializeField]
        public SystemsList[] systemsLists;

        public IProtoSystems systems;
    }
}
