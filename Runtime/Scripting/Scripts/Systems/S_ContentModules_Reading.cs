
using System.IO;

using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;

namespace GBB.Scripting
{
    internal sealed class S_ContentModules_Reading : ASystem, IProtoInitSystem
    {
        [DI] ScriptCore scriptCore;

        [DI] ContentModules_Data contentModules_Data;

        public void Init(IProtoSystems systems)
        {
            //Инициализируем словари не компилированных объектов
            scriptCore.ContentObjects_InitNotCompilatedDictionaries();

            ContentModules_Reading();
        }

        void ContentModules_Reading()
        {
            //Для каждого модуля
            for (int a = 0; a < contentModules_Data.contentModules.Length; a++)
            {
                ContentModule_GetPaths(contentModules_Data.contentModules[a]);

                ContentModule_Reading(contentModules_Data.contentModules[a]);
            }
        }

        void ContentModule_GetPaths(
            D_ContentModule contentModule)
        {
            //Получаем пути к папкам контента
            string[] contentFoldersRaw = Directory.GetDirectories(contentModule.selfPath + ContentModules_Data.contentFolder);

            //Формируем словарь путей папок
            for(int a = 0; a < contentFoldersRaw.Length; a++)
            {
                contentModule.contentObjectTypeFolders.Add(
                    Path.GetFileName(contentFoldersRaw[a]),
                    contentFoldersRaw[a]);
            }
        }

        void ContentModule_Reading(
            D_ContentModule contentModule)
        {
            //Берём коды типов объектов
            ref string[] cOTypeCodes = ref scriptCore.ContentObjectTypeCodes;

            //Для каждого типа объекта
            for (int a = 0; a < cOTypeCodes.Length; a++)
            {
                //Если модуль содержит такой тип объекта
                if (contentModule.contentObjectTypeFolders.TryGetValue(cOTypeCodes[a], out string cOTypeFolder))
                {
                    //Получаем пути к файлам
                    string[] cOTypeFiles = Directory.GetFiles(
                        cOTypeFolder, "*.txt");

                    //Для каждого файла
                    for(int b = 0; b < cOTypeFiles.Length; b++)
                    {
                        //Открываем файл
                        StreamReader sR = new(cOTypeFiles[b]);

                        //Пока файл не закончился
                        while(sR.EndOfStream != true)
                        {
                            //Если тип следующего объекта - блок
                            if (ContentObject_ReadNext(
                                sR,
                                out ALoadingObject lO, out LoadingLineType lOType)
                                && lOType == LoadingLineType.Block)
                            {
                                scriptCore.ContentObject_AddReaded(
                                    cOTypeCodes[a], lO as LO_Block);
                            }
                        }

                        //Закрываем файл
                        sR.Close();
                    }
                }
            }
        }

        bool ContentObject_ReadNext(
            StreamReader sR,
            out ALoadingObject lO, out LoadingLineType lOType)
        {
            //Берём следующую непустую строку и очищаем её
            string line = sR.ReadLine();

            lOType = LoadingLineType.None;
            lO = null;

            //Если строка пуста, возвращаем, что считывание невозможно
            if(line == null)
            {
                return false;
            }

            line = Line_Refine(line);

            //Если строка не пуста, считываем объект
            if (line != "")
            {
                //Читаем строку
                int cursor = 0;
                while (cursor < line.Length)
                {
                    char curChar = line[cursor];

                    //Если текущий символ - символ присваивания
                    if (curChar == ScriptCore.assignOperator)
                    {
                        //Если следующий символ - открывающая скобка, считываем блок
                        if (line[cursor + 1] == ScriptCore.openedBracket)
                        {
                            //Считываем блок
                            LO_Block block = new(
                                new LO_Scalar(line[..cursor]));

                            //Определяем, закрыт ли блок
                            LoadingLineType innerLineType;

                            //Пока считывание не возвращает закрытие блока
                            while(ContentObject_ReadNext(
                                sR,
                                out ALoadingObject innerLO, out innerLineType)
                                && innerLineType != LoadingLineType.BlockEnd)
                            {
                                //Заносим объект в список соответственно типу
                                if(innerLineType == LoadingLineType.Scalar)
                                {
                                    LO_Scalar innerScalar = innerLO as LO_Scalar;

                                    block.scalars.Add(innerScalar);
                                }
                                else if(innerLineType == LoadingLineType.Assignment)
                                {
                                    LO_Assignment innerAssignment = innerLO as LO_Assignment;

                                    block.assignments.Add(innerAssignment);
                                    //block.assignments.TryAdd(innerAssignment.KeyScalar.ValueString, innerAssignment);
                                }
                                else if(innerLineType == LoadingLineType.Block)
                                {
                                    LO_Block innerBlock = innerLO as LO_Block;

                                    block.blocks.Add(innerBlock);
                                    //block.blocks.TryAdd(innerBlock.KeyScalar.ValueString, innerBlock);
                                }
                            }

                            //Если блок был закрыт, возвращаем его
                            if(innerLineType == LoadingLineType.BlockEnd)
                            {
                                lOType = LoadingLineType.Block;
                                lO = block;

                                return true;
                            }
                            //Возвращаем, что считывание невозможно
                            else
                            {
                                lOType = LoadingLineType.None;
                                lO = null;

                                return false;
                            }
                        }
                        //Возвращаем, что строка - это присваивание
                        else
                        {
                            lOType = LoadingLineType.Assignment;
                            lO = new LO_Assignment(
                                new LO_Scalar(line[..cursor]), new LO_Scalar(line[(cursor + 1)..]));

                            return true;
                        }
                    }
                    //Иначе, если текущий символ - закрывающая скобка
                    else if(curChar == ScriptCore.closedBracket)
                    {
                        //Возвращаем, что достигнут конец блока
                        lOType = LoadingLineType.BlockEnd;
                        lO = null;

                        return true;
                    }

                    //TEST
                    cursor++;
                }

                //Возвращаем, что строка - это скаляр
                lOType = LoadingLineType.Scalar;
                lO = new LO_Scalar(line);

                return true;
            }
            //Возвращаем, что объекта в строке нет
            else
            {
                return true;
            }
        }

        string Line_Refine(
            string line)
        {
            line = line.ToLower();

            line = line.Replace(" ", "");
            line = line.Replace("\t", "");

            return line;
        }
    }
}
