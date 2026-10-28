// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
        private readonly Dictionary<DataKey, LoginableSpecializationItem> userKeys = new Dictionary<DataKey, LoginableSpecializationItem>();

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
            if (!item.UserKey.IsEmpty)
            {
                userKeys.Add(item.UserKey, item);
            }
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
        /// <param name="userKey"></param>
        /// <returns></returns>
        public LoginableSpecializationItem Get(DataKey userKey)
        {
            return userKeys[userKey];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userKey"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(DataKey userKey, out LoginableSpecializationItem item)
        {
            return userKeys.TryGetValue(userKey, out item);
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
