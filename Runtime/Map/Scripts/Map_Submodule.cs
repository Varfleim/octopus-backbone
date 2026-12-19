
using GBB.Scripting;

using System.Net.Http.Headers;

using UnityEngine;

namespace GBB.Map
{
    internal sealed class Map_Submodule : AGameSubmodule
    {
        [SerializeField]
        private Map_Data mapData;
        [SerializeField]
        private ScriptModule_Map scriptModule_Map;

        public override void Systems_Add(GameStartup startup)
        {
            //Добавляем системы инициализации
            #region Init
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_ScriptModule_Add<ScriptModule_Map>>(SystemWeight.StartSystemWeight));
            //Создание карт
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_Map_Creation>(SystemWeight.PostSystemWeight));

            //Создаём основные компоненты провинций
            startup.Systems_Add(
                SystemsGroups.Init,
                System_New<S_ProvinceCore_Creation>(SystemWeight.PostSystemWeight));
            #endregion

            //Добавляем покадровые системы

            //Добавляем системы рендеринга

            //Добавляем потиковые системы
            #region Tick
            //Создание карт
            startup.Systems_Add(
                SystemsGroups.Tick,
                System_New<S_Map_Creation>(SystemWeight.SystemWeight));

            //Создаём основные компоненты провинций
            startup.Systems_Add(
                SystemsGroups.Tick,
                System_New<S_ProvinceCore_Creation>(SystemWeight.SystemWeight));
            #endregion
        }

        public override void Aspects_Add(
            AHierarchyAspect parentAspect)
        {
            //Создаём аспекты и присоединяем их к родительскому
            A_Map map_A = new();
            parentAspect.childrenAspects.Add(map_A);
        }

        public override void Data_Inject(GameStartup startup)
        {
            //Вводим данные
            startup.Data_Inject(mapData);
            startup.Data_Inject(scriptModule_Map);
        }
    }
}
