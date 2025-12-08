using Ea.Json;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(EqrData))]
    public class EqrDataTable: IEnumerable<EqrData>, IXmlEnumerable
    {
        private readonly List<EqrData> list = new List<EqrData>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal EqrDataTable(Eqr parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Eqr Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(EqrData item)
        {
            list.Add(item);
            item.Container = this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((EqrData)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<EqrData> IEnumerable<EqrData>.GetEnumerator()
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
    }
}
