using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LoginableSpecializationItemCollection : IEnumerable<LoginableSpecializationItem>
    {
        private readonly LoginableSpecialization owner;
        private readonly Dictionary<Comb, LoginableSpecializationItem> dictionary = new Dictionary<Comb, LoginableSpecializationItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal LoginableSpecializationItemCollection(LoginableSpecialization owner)
        {
            this.owner = owner;
        }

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
        public void Add(LoginableSpecializationItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            dictionary.Add(item.LoginableId, item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        public LoginableSpecializationItem Get(Comb loginableId)
        {
            return dictionary[loginableId];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginableId"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb loginableId, out LoginableSpecializationItem item)
        {
            return dictionary.TryGetValue(loginableId, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        public bool Remove(Comb loginableId)
        {
            return dictionary.Remove(loginableId);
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

            XmlNode rootNode = XmlUtil.CreateChildElement(parentNode, nameof(LoginableSpecialization.Items));
            foreach(LoginableSpecializationItem item in this)
            {
                item.Serialize(runningContext, rootNode);
            }
        }

        IEnumerator<LoginableSpecializationItem> IEnumerable<LoginableSpecializationItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
