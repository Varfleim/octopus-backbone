namespace GBB.Scripting
{
    public abstract class ASO_Named : AStandardObject
    {
        /// <summary>
        /// Создание стандарта
        /// </summary>
        public ASO_Named(
            bool isUnique) : base()
        {
            this.isUnique = isUnique;

            keyScalar = new(ScriptCore.StringStandard);
        }

        /// <summary>
        /// Копирование стандарта
        /// </summary>
        /// <param name="anotherNamedSO"></param>
        public ASO_Named(
            ASO_Named anotherNamedSO) : base(anotherNamedSO)
        {
            isUnique = anotherNamedSO.isUnique;

            keyScalar = new(anotherNamedSO.keyScalar);
        }

        internal readonly bool isUnique;

        public readonly SO_Scalar keyScalar;
    }
}
