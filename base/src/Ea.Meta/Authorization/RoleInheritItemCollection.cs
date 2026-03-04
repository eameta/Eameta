using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(RoleInheritItem))]
    public sealed class RoleInheritItemCollection : IEnumerable<RoleInheritItem>, IXmlEnumerable
    {
        private readonly Dictionary<Comb, RoleInheritItem> dictionary = new Dictionary<Comb, RoleInheritItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((RoleInheritItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transference"></param>
        public void Add(RoleInheritItem transference)
        {
            ArgumentValidation.CheckNull("transference", transference);
            dictionary.Add(transference.Id, transference);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            return dictionary.Remove(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return dictionary.ContainsKey(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public RoleInheritItem Get(Comb id)
        {
            return dictionary[id];
        }

        IEnumerator<RoleInheritItem> IEnumerable<RoleInheritItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
