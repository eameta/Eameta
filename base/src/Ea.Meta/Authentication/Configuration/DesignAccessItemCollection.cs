using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DesignAccessItemCollection : IEnumerable<DesignAccessItem>
    {
        private readonly DesignAccess owner;
        private readonly List<DesignAccessItem> list = new List<DesignAccessItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal DesignAccessItemCollection(DesignAccess owner)
        {
            this.owner = owner;
        }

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
        /// <param name="item"></param>
        public void Add(DesignAccessItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void Remove(int index)
        {
            list.RemoveAt(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            if (Count == 0)
            {
                return;
            }

            XmlNode rootNode = XmlUtil.CreateChildElement(parentNode, nameof(DesignAccess.Items));
            foreach(DesignAccessItem item in this)
            {
                item.Serialize(runningContext, rootNode);
            }
        }

        IEnumerator<DesignAccessItem> IEnumerable<DesignAccessItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
