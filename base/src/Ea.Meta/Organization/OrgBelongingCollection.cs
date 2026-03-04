using System;
using System.Collections.Generic;
using Ea.Xml;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(OrgBelonging))]
    public sealed class OrgBelongingCollection: IEnumerable<OrgBelonging>, IXmlEnumerable
    {
        private readonly Dictionary<Comb, OrgBelonging> dictionary = new Dictionary<Comb, OrgBelonging>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((OrgBelonging) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="belonging"></param>
        public void Add(OrgBelonging belonging)
        {
            ArgumentValidation.CheckNull("belonging", belonging);
            dictionary.Add(belonging.Id, belonging);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public OrgBelonging Get(Comb id)
        {
            return dictionary[id];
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
        public bool Remove(Comb id)
        {
            return dictionary.Remove(id);
        }

        IEnumerator<OrgBelonging> IEnumerable<OrgBelonging>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
