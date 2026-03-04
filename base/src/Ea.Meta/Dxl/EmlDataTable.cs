using Ea.Json;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(EmlData))]
    public class EmlDataTable: IEnumerable<EmlData>, IXmlEnumerable
    {
        private readonly List<EmlData> list = new List<EmlData>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Add(EmlData data)
        {
            list.Add(data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<EmlData> IEnumerable<EmlData>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        void IXmlEnumerable.Add(object data)
        {
            Add((EmlData)data);
        }
    }
}
