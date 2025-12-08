using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(IslandModifyInstruction))]
    public sealed class IslandModifyInstructionCollection: IEnumerable<IslandModifyInstruction>, IXmlEnumerable
    {
        private readonly List<IslandModifyInstruction> list = new List<IslandModifyInstruction>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instruction"></param>
        public void Add(IslandModifyInstruction instruction)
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
            Add((IslandModifyInstruction) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IslandModifyInstruction> IEnumerable<IslandModifyInstruction>.GetEnumerator()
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
