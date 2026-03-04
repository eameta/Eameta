using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(IslandDeleteInstruction))]
    public sealed class IslandDeleteInstructionCollection : IEnumerable<IslandDeleteInstruction>, IXmlEnumerable
    {
        private readonly List<IslandDeleteInstruction> list = new List<IslandDeleteInstruction>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instruction"></param>
        public void Add(IslandDeleteInstruction instruction)
        {
            ArgumentValidation.CheckNull("instruction", instruction);
            list.Add(instruction);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((IslandDeleteInstruction)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<IslandDeleteInstruction> IEnumerable<IslandDeleteInstruction>.GetEnumerator()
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
