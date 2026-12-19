using System;
using System.Collections.Generic;

using UnityEngine;

namespace GBB.Scripting
{
    [Serializable]
    public sealed class LO_Block : ALO_Named
    {
        public LO_Block(
            LO_Scalar keyScalar) : base(keyScalar)
        {
            scalars = new();
            assignments = new();
            blocks = new();
        }

        [SerializeField]
        public List<LO_Scalar> scalars;
        [SerializeField]
        public List<LO_Assignment> assignments;
        //public Dictionary<string, LO_Assignment> assignments;
        //private List<LO_Assignment> serAssignments;
        [SerializeField]
        public List<LO_Block> blocks;
        //public Dictionary<string, LO_Block> blocks;
        //private List<LO_Block> serBlocks;

        public bool Assignment_TryGet(
            string assignmentCode, out LO_Assignment assignment)
        {
            for (int a = 0; a < assignments.Count; a++)
            {
                if (assignments[a].KeyScalar.ValueString == assignmentCode)
                {
                    assignment = assignments[a];
                    return true;
                }
            }

            assignment = null;
            return false;
        }

        public void Assignment_Remove(
            string assignmentCode)
        {
            for (int a = assignments.Count - 1; a >= 0; a--)
            {
                if (assignments[a].KeyScalar.ValueString == assignmentCode)
                {
                    assignments.RemoveAt(a);
                }
            }
        }

        internal void Assignment_CheckUnique(
            string assignmentCode)
        {
            bool first = true;

            for (int a = assignments.Count - 1; a >= 0; a--)
            {
                if (assignments[a].KeyScalar.ValueString == assignmentCode)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        assignments.RemoveAt(a);
                    }
                }
            }
        }

        public bool Block_TryGet(
            string blockCode, out LO_Block block)
        {
            for(int a=0; a < blocks.Count; a++)
            {
                if (blocks[a].KeyScalar.ValueString == blockCode)
                {
                    block = blocks[a];
                    return true;
                }
            }

            block = null;
            return false;
        }

        public void Block_Remove(
            string blockCode)
        {
            for (int a = blocks.Count - 1; a >= 0; a--)
            {
                if (blocks[a].KeyScalar.ValueString == blockCode)
                {
                    blocks.RemoveAt(a);
                }
            }
        }

        internal void Block_CheckUnique(
            string blockCode)
        {
            bool first = true;

            for (int a = blocks.Count - 1; a >= 0; a--)
            {
                if (blocks[a].KeyScalar.ValueString == blockCode)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        blocks.RemoveAt(a);
                    }
                }
            }
        }
        internal void Serialize()
        {
            //serScalars = new();
            //for(int a = 0; a < scalars.Count; a++)
            //{
            //    serScalars.Add(scalars[a]);
            //}

            //serAssignments = new();
            //foreach (KeyValuePair<string, LO_Assignment> kVP_Assignment in assignments)
            //{
            //    serAssignments.Add(kVP_Assignment.Value);
            //}

            //serBlocks = new();
            //foreach (KeyValuePair<string, LO_Block> kVP_Block in blocks)
            //{
            //    serBlocks.Add(kVP_Block.Value);
            //    kVP_Block.Value.Serialize();
            //}
        }

        public override string ToString()
        {
            return $"{KeyScalar.ValueString} = {scalars.Count} / {assignments.Count} / {blocks.Count}";
        }
    }
}
