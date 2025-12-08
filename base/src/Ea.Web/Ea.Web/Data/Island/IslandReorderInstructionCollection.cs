using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(IslandReorderInstruction))]
    public sealed class IslandReorderInstructionCollection: IEnumerable<IslandReorderInstruction>, IXmlEnumerable
    {
        private readonly List<IslandReorderInstruction> list = new List<IslandReorderInstruction>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instruction"></param>
        public void Add(IslandReorderInstruction instruction)
        {
            ArgumentValidation.CheckNull(nameof(instruction), instruction);
            list.Add(instruction);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((IslandReorderInstruction) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IslandReorderInstruction> IEnumerable<IslandReorderInstruction>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
