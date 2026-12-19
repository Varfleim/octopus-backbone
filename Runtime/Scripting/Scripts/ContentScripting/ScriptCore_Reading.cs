
using System;
using System.Collections.Generic;

namespace GBB.Scripting
{
    public partial class ScriptCore
    {
        public static List<Tuple<string, string>> ScriptedObjectList_Split(
            string stringListStr)
        {
            //Создаём список для строк
            List<Tuple<string, string>> strings = new();

            int iterStop = 0;

            //Читаем строку
            int cursor = 0;
            while (cursor < stringListStr.Length)
            {
                iterStop++;
                if (iterStop > stringListStr.Length)
                {
                    UnityEngine.Debug.LogError("Бесконечный цикл! " + stringListStr);
                    break;
                }

                char curChar = stringListStr[cursor];

                //У нас есть три варианта объекта:
                // Блок - когда есть символ присвоения и открытая скобка
                // Присвоение - когда есть символ присвоения и нет открытой скобки
                // Строка - когда нет символа присвоения

                //Если текущий символ - символ присваивания
                if (curChar == ScriptCore.assignOperator)
                {
                    //Если следующий символ - открывающая скобка
                    if (stringListStr[cursor + 1] == ScriptCore.openedBracket)
                    {
                        //Считаем скобки
                        int openedBracket = 0;
                        int closedBracket = 0;

                        //Читаем строку
                        int innerCursor = cursor + 1;
                        while (innerCursor < stringListStr.Length)
                        {
                            char innerCurChar = stringListStr[innerCursor];

                            if (innerCurChar == ScriptCore.openedBracket)
                            {
                                openedBracket++;
                            }
                            else if (innerCurChar == ScriptCore.closedBracket)
                            {
                                closedBracket++;
                            }

                            //Если текущий символ - смена строки и количество скобок равно
                            if (innerCurChar == '\n'
                                && openedBracket == closedBracket)
                            {
                                //Записываем объект в список
                                strings.Add(new(
                                    stringListStr[..cursor],
                                    stringListStr[(cursor + 3)..(innerCursor - 1)]));

                                //Если это не конец строки, то удаляем объект из строки
                                if (innerCursor != stringListStr.Length)
                                {
                                    stringListStr = stringListStr[(innerCursor + 1)..];
                                    iterStop = 0;
                                }

                                //Начинаем читать строку заново
                                cursor = 0;

                                break;
                            }

                            innerCursor++;
                        }
                    }
                    //Иначе текущий символ - символ присваивания
                    else
                    {
                        //Читаем строку
                        int innerCursor = cursor + 1;
                        while (innerCursor < stringListStr.Length)
                        {
                            char innerCurChar = stringListStr[innerCursor];

                            //Если текущий символ - смена строки
                            if (innerCurChar == '\n')
                            {
                                //Записываем объект в список
                                strings.Add(new(
                                    stringListStr[..cursor],
                                    stringListStr[(cursor + 1)..innerCursor]));

                                //Если это не конец строки, то удаляем объект из строки
                                if (innerCursor != stringListStr.Length)
                                {
                                    stringListStr = stringListStr[(innerCursor + 1)..];
                                    iterStop = 0;
                                }

                                //Начинаем читать строку заново
                                cursor = 0;

                                break;
                            }

                            innerCursor++;
                        }
                    }
                }
                //Иначе, если текущий символ - смена строки
                else if (curChar == '\n')
                {
                    //Записываем объект в список
                    strings.Add(new(
                        stringListStr[..cursor],
                        ""));

                    //Если это не конец строки, то удаляем объект из исходной строки
                    if (cursor != stringListStr.Length - 1)
                    {
                        stringListStr = stringListStr[(cursor + 1)..];
                        iterStop = 0;
                    }
                    else
                    {
                        break;
                    }

                    //Начинаем читать строку заново
                    cursor = 0;
                }
                else
                {
                    cursor++;
                }
            }

            return strings;
        }

        #region ContentObject
        
        #endregion
    }
}
