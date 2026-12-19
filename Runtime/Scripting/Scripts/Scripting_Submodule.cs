
using UnityEngine;

namespace GBB.Scripting
{
    internal class Scripting_Submodule : AGameSubmodule
    {
        [SerializeField]
        private ScriptCore scriptCore;
        [SerializeField]
        private ContentModules_Data contentModules_Data;

        public override void Systems_Add(
            GameStartup startup)
        {
            //Добавляем системы инициализации
            #region Init
            //Инициализация модулей скриптинга
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_ScriptModules_Init>(SystemWeight.PreSystemWeight));

            //Чтение контента
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_ContentModules_Reading>(SystemWeight.PreSystemWeight));
            //Проверка контента
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_Content_Validation>(SystemWeight.PreSystemWeight));
            //Загрузка контента
            //startup.Systems_Add(
            //    SystemsGroups.Init,
            //    System_New<S_Content_Loading>(SystemWeight.PreSystemWeight));
            #endregion
        }

        public override void Data_Inject(
            GameStartup startup)
        {
            //Вводим данные
            scriptCore.world = startup.DefaultWorld;
            startup.Data_Inject(scriptCore);
            startup.Data_Inject(contentModules_Data);
        }
    }
}
