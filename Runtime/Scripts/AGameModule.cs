
using UnityEngine;

namespace GBB
{
    public abstract class AGameModule : MonoBehaviour
    {
        public AGameSubmodule[] submodules;

        protected AHierarchyAspect mainAspect;

        public abstract AHierarchyAspect MainAspects_InitAndGet();

        public void SubmoduleAspects_AddToMain()
        {
            //Для каждого подмодуля
            for (int a = 0; a < submodules.Length; a++)
            {
                //Добавляем аспекты
                submodules[a].Aspects_Add(mainAspect);
            }
        }

        public int Submodules_AddSystems(
            GameStartup startup,
            int submodulesCount)
        {
            //Для каждого подмодуля
            for (int a = 0; a < submodules.Length; a++)
            {
                //Инициализируем подмодуль
                submodules[a].Submodule_Initialization(submodulesCount);

                //Добавляем системы
                submodules[a].Systems_Add(startup);

                //Увеличиваем счётчик подмодулей
                submodulesCount++;
            }

            //Возвращаем увеличенный счётчик
            return submodulesCount;
        }

        public void Submodules_InjectData(GameStartup startup)
        {
            //Для каждого подмодуля
            for (int a = 0; a < submodules.Length; a++)
            {
                //Заносим данные
                submodules[a].Data_Inject(startup);
            }
        }
    }
}
