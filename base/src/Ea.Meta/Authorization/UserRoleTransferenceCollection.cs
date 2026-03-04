using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(UserRoleTransference))]
    public sealed class UserRoleTransferenceCollection : IEnumerable<UserRoleTransference>, IXmlEnumerable
    {
        private readonly Dictionary<Comb, UserRoleTransference> dictionary = new Dictionary<Comb, UserRoleTransference>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((UserRoleTransference)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transference"></param>
        public void Add(UserRoleTransference transference)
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
        public UserRoleTransference Get(Comb id)
        {
            return dictionary[id];
        }

        IEnumerator<UserRoleTransference> IEnumerable<UserRoleTransference>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
