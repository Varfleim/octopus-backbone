namespace GBB.Scripting
{
    public sealed class SO_Assignment : ASO_Named
    {
        /// <summary>
        /// Создание стандарта с нуля
        /// </summary>
        /// <param name="valueScalar"></param>
        public SO_Assignment(
            bool isUnique,
            SO_Scalar valueScalar) : base(isUnique)
        {
            this.valueScalar = valueScalar;
        }

        /// <summary>
        /// Копирование стандарта
        /// </summary>
        /// <param name="anotherAssignment"></param>
        public SO_Assignment(
            SO_Assignment anotherAssignment) : base(anotherAssignment)
        {
            valueScalar = new(anotherAssignment.valueScalar);
        }

        public readonly SO_Scalar valueScalar;
    }                                     
}
