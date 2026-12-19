namespace GBB.Scripting
{
    public abstract class AStandardObject
    {
        /// <summary>
        /// Создание стандарта
        /// </summary>
        /// <param name="isRequired"></param>
        public AStandardObject(
            )//bool isRequired)
        {
            //this.isRequired = isRequired;
        }

        /// <summary>
        /// Копирование стандарта
        /// </summary>
        /// <param name="anotherStandardObject"></param>
        public AStandardObject(
            AStandardObject anotherStandardObject)
        {
            //isRequired = anotherStandardObject.isRequired;
        }

        //public readonly bool isRequired;
    }
}
