using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BatchModifyItem), false)]
    public sealed class BatchModifyItemCollection: IEnumerable<BatchModifyItem>, IXmlEnumerable
    {
        private readonly BatchModification owner;
        private readonly Dictionary<string, BatchModifyItem> dictionary = new Dictionary<string, BatchModifyItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BatchModifyItemCollection(BatchModification owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(BatchModifyItem item)
        {
            dictionary.Add(item.FieldName, item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((BatchModifyItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        public void Remove(string fieldName)
        {
            dictionary.Remove(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<BatchModifyItem> IEnumerable<BatchModifyItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
