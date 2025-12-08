using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceItemCollection: IEnumerable<MetaResourceItem>
    {
        private readonly Dictionary<string, MetaResourceItem> dictionary = new Dictionary<string, MetaResourceItem>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(MetaResourceItem item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary.Add(item.Name, item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Set(MetaResourceItem item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary[item.Name] = item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public MetaResourceItem Delete(string name)
        {
            ArgumentValidation.CheckNull("name", name);
            MetaResourceItem item;
            if (dictionary.TryGetValue(name, out item))
            {
                dictionary.Remove(name);
                return item;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(string name, out MetaResourceItem item)
        {
            ArgumentValidation.CheckNull("name", name);
            return dictionary.TryGetValue(name, out item);
        }

        IEnumerator<MetaResourceItem> IEnumerable<MetaResourceItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
