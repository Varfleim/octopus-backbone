namespace GBB.Scripting
{
    public sealed class SO_Scalar : AStandardObject
    {
        /// <summary>
        /// Создание стандарта
        /// </summary>
        /// <param name="valueType"></param>
        public SO_Scalar(
            ValueType valueType) : base()
        {
            this.valueType = valueType;
        }

        /// <summary>
        /// Копирование стандарта
        /// </summary>
        /// <param name="anotherScalar"></param>
        public SO_Scalar(
            SO_Scalar anotherScalar) : base(anotherScalar)
        {
            valueType = anotherScalar.valueType;
        }

        public readonly ValueType valueType;
    }
}
