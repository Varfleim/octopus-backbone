
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace GBB.Scripting
{
    public sealed class S_ScriptModule_Add<TScriptModule> : ASystem, IProtoInitSystem
        where TScriptModule : AScriptModule
    {
        [DI] ScriptCore scriptCore;

        [DI] TScriptModule scriptModule;

        public void Init(IProtoSystems systems)
        {
            scriptCore.ScriptModule_Add(scriptModule);
        }
    }
}
