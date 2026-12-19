
using GBB.Scripting;

using UnityEngine;

namespace GBB.Core
{
    internal sealed class Core_Submodule : AGameSubmodule
    {
        [SerializeField]
        private Core_Data core_Data;
        [SerializeField]
        private ScriptModule_Core scriptModule_Core;

        public override void Systems_Add(
            GameStartup startup)
        {
            //Добавляем системы инициализации
            #region Init
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_ScriptModule_Add<ScriptModule_Core>>(SystemWeight.StartSystemWeight));
            //Инициализация RNG
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_Random_Test>(SystemWeight.StartSystemWeight));

            //Очистка событий
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_Events_Clear>(SystemWeight.EndSystemWeight));
            #endregion
        }

        public override void Data_Inject(
            GameStartup startup)
        {
            //Вводим данные
            startup.Data_Inject(core_Data);
            scriptModule_Core.core_Data = core_Data;
            startup.Data_Inject(scriptModule_Core);

        }
    }
}
