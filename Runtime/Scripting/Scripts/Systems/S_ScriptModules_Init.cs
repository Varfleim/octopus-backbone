
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace GBB.Scripting
{
    internal sealed class S_ScriptModules_Init : ASystem, IProtoInitSystem
    {
        [DI] ScriptCore scriptCore;

        public void Init(IProtoSystems systems)
        {
            //Инициализируем модули скриптинга
            scriptCore.ScriptModules_Init();
        }
    }
}
