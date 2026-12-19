
using System;
using System.Collections.Generic;

using UnityEngine;

using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using Leopotam.EcsProto.Unity;
using Leopotam.EcsProto.Unity.Ugui;
using Leopotam.EcsProto.ConditionalSystems;

namespace GBB
{
    public sealed class GameStartup : MonoBehaviour
    {
        public ProtoWorld DefaultWorld
        {
            get
            {
                return world;
            }
        }
        ProtoWorld world;

        [SerializeField]
        SystemsGroup[] systemsGroups;

        A_Core coreAspect;

        #region Map
        public GameObject coreObject;
        public GameObject mapObject;
        public Collider mapCollider;
        #endregion

        #region Camera
        public Transform mapCamera;
        public Transform swiwel;
        public Transform stick;
        public new Camera camera;
        #endregion

        public AGameModule[] modules;

        void Start()
        {
            //Инициализируем пулы списков
            ListPools_Init();

            //Инициализируем семена
            UnityEngine.Random.InitState(0);

            //Инициализируем аспекты
            Aspects_Init();

            //Инициализируем группы систем
            SystemsGroups_Init();

            systemsGroups[(int)SystemsGroups.Frame].systems.AddModule(new UnityModule());
            systemsGroups[(int)SystemsGroups.Frame].systems.AddModule(new UnityUguiModule(default, 100000));
            
            //Инициализируем данные
            RuntimeData runtimeData = coreObject.AddComponent(typeof(RuntimeData)) as RuntimeData;

            //Создаём счётчик подмодулей
            int submodulesCount = 0;

            //Для каждого модуля добавляем системы
            for (int a = 0; a < modules.Length; a++)
            {
                //Добавляем системы
                submodulesCount = modules[a].Submodules_AddSystems(
                    this,
                    submodulesCount);
            }

            //Для каждого модуля вводим данные
            for (int a = 0; a < modules.Length; a++)
            {
                //Вводим данные
                modules[a].Submodules_InjectData(this);
            }

            //Вводим данные
            Data_Inject(runtimeData);

            //Инициализируем системы
            for (int a = 0; a < systemsGroups.Length; a++)
            {
                systemsGroups[a].systems.Init();
            }

            TimeTickSystem.Create();

            TimeTickSystem.OnTick += delegate (object sender, TimeTickSystem.OnTickEventArgs e)
            {
                if (runtimeData.isGameActive == true)
                {
                    Debug.Log("Tick Start " + DateTime.Now.ToString("hh:mm:ss:fff"));
                    systemsGroups[(int)SystemsGroups.Tick].systems?.Run();
                    Debug.Log("Tick End, Tick Render Start " + DateTime.Now.ToString("hh:mm:ss:fff"));
                    systemsGroups[(int)SystemsGroups.TickRender].systems?.Run();
                    Debug.Log("Tick Render End " + DateTime.Now.ToString("hh:mm:ss:fff"));
                }
            };
        }

        void Update()
        {
            Debug.Log("Frame Start " + DateTime.Now.ToString("hh:mm:ss:fff"));

            systemsGroups[(int)SystemsGroups.Frame].systems?.Run();

            Debug.Log("Frame End, Render Start " + DateTime.Now.ToString("hh:mm:ss:fff"));

            systemsGroups[(int)SystemsGroups.FrameRender].systems?.Run();

            Debug.Log("Render End " + DateTime.Now.ToString("hh:mm:ss:fff"));
        }

        void OnDestroy()
        {
            for (int a = 0; a < systemsGroups.Length; a++)
            {
                systemsGroups[a].systems?.Destroy();
                systemsGroups[a].systems = null;
            }

            world?.Destroy();
            world = null;
        }

        void ListPools_Init()
        {

        }

        void Aspects_Init()
        {
            //Создаём корневой аспект
            coreAspect = new();

            //Добавляем аспект UGUI
            coreAspect.childrenAspects.Add(new UnityUguiAspect());

            for(int a = 0; a < modules.Length; a++)
            {
                //Инициализируем главный аспект модуля и заносим его в дочерние ядра
                coreAspect.childrenAspects.Add(modules[a].MainAspects_InitAndGet());

                //Добавляем дочерние аспекты модуля в главный
                modules[a].SubmoduleAspects_AddToMain();
            }

            //Создаём основной мир
            world = new(coreAspect);
        }

        void SystemsGroups_Init()
        {
            SystemsGroups[] groups = new SystemsGroups[]
            {
                SystemsGroups.Init,
                SystemsGroups.Frame,
                SystemsGroups.FrameRender,
                SystemsGroups.Tick,
                SystemsGroups.TickRender
            };
            SystemWeight[] weights = new SystemWeight[]
            {
                SystemWeight.StartSystemWeight,
                SystemWeight.PreSystemWeight,
                SystemWeight.SystemWeight,
                SystemWeight.PostSystemWeight,
                SystemWeight.EndSystemWeight
            };

            //Создаём массив групп систем
            systemsGroups = new SystemsGroup[groups.Length];

            //Для каждой группы
            for (int a = 0; a < systemsGroups.Length; a++)
            {
                //Создаём группу
                systemsGroups[a] = new()
                {
                    //Создаём массив списков систем
                    systemsLists = new SystemsList[weights.Length],

                    //Создаём ПротоСистемы
                    systems = new ProtoSystems(world)
                };

                //Создаём списки систем
                for (int b = 0; b < systemsGroups[a].systemsLists.Length; b++)
                {
                    systemsGroups[a].systemsLists[b] = new();
                }

                //Добавляем обязательные модули
                systemsGroups[a].systems.AddModule(new AutoInjectModule());
            }
        }

        void Systems_AddToProto(
            SystemsGroups systemsGroup,
            SystemWeight systemWeight, params IProtoSystem[] systemObjects)
        {
            for(int a = 0; a < systemObjects.Length; a++)
            {
                systemsGroups[(int)systemsGroup].systems.AddSystem(
                    systemObjects[a], (int)systemWeight);
            }
        }

        void Systems_AddToList(
            SystemsGroups systemsGroup,
            SystemWeight systemWeight, params ASystem[] systemObjects)
        {
            for(int a = 0; a < systemObjects.Length; a++)
            {
                systemObjects[a].systemsGroupIndex = (int)systemsGroup;
                systemsGroups[(int)systemsGroup].systemsLists[(int)systemWeight - 1].systems.Add(systemObjects[a]);
            }
        }

        public void Systems_Add(
            SystemsGroups systemsGroup,
            params ASystem[] systemObjects)
        {
            Systems_AddToProto(
                systemsGroup,
                systemObjects[0].systemWeight, systemObjects);
            Systems_AddToList(
                systemsGroup,
                systemObjects[0].systemWeight, systemObjects);
        }

        public void ConditionalSystems_Add(
            SystemsGroups systemsGroup,
            IConditionalSystemSolver groupSolver,
            params ASystem[] systemObjects)
        {
            Systems_AddToProto(
                systemsGroup,
                systemObjects[0].systemWeight,
                new ConditionalSystem(
                    groupSolver,
                    true,
                    systemObjects));
            Systems_AddToList(
                systemsGroup,
                systemObjects[0].systemWeight, systemObjects);
        }

        public GameObject DataObject_Add()
        {
            //Создаём новый объект для компонента данных
            GameObject newDataObject = new GameObject();

            //Прикрепляем его к корневому объекту
            newDataObject.transform.SetParent(coreObject.transform);

            //Возвращаем объект
            return newDataObject;
        }

        public void Data_Inject(object inject)
        {
            for(int a = 0; a < systemsGroups.Length; a++)
            {
                systemsGroups[a].systems.AddService(inject);
            }
        }
    }
}
