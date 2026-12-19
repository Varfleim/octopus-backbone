using System.Collections.Generic;

namespace GBB.Scripting
{
    public sealed class SO_Block : ASO_Named
    {
        /// <summary>
        /// Создание стандарта
        /// </summary>
        /// <param name="scalars"></param>
        /// <param name="assignments"></param>
        /// <param name="blocks"></param>
        public SO_Block(
            bool isUnique,
            SO_Scalar scalars,
            Dictionary<string, SO_Assignment> assignments,
            Dictionary<string, SO_Block> blocks) : base(isUnique)
        {
            this.scalars = scalars;
            this.assignments = assignments;
            this.blocks = blocks;
        }

        /// <summary>
        /// Копирование стандарта
        /// </summary>
        /// <param name="anotherBlock"></param>
        public SO_Block(
            SO_Block anotherBlock) : base(anotherBlock)
        {
            scalars = anotherBlock.scalars != null ? new(anotherBlock.scalars) : null;

            if (anotherBlock.assignments != null)
            {
                assignments = new();
                foreach (KeyValuePair<string, SO_Assignment> kVP_Assignment in anotherBlock.assignments)
                {
                    assignments.Add(
                        kVP_Assignment.Key, new(kVP_Assignment.Value));
                }
            }

            if (anotherBlock.blocks != null)
            {
                blocks = new();
                foreach (KeyValuePair<string, SO_Block> kVP_Block in anotherBlock.blocks)
                {
                    blocks.Add(
                        kVP_Block.Key, new(kVP_Block.Value));
                }
            }
        }

        public bool IsContainScalars
        {
            get
            {
                return scalars != null;
            }
        }
        public readonly SO_Scalar scalars;

        public bool IsContainAssignments
        {
            get
            {
                return assignments != null;
            }
        }
        public readonly Dictionary<string, SO_Assignment> assignments;

        public bool IsContainBlocks
        {
            get
            {
                return blocks != null;
            }
        }
        public readonly Dictionary<string, SO_Block> blocks;
    }
}
