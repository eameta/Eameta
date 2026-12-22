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
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户角色膨胀配置集合
    /// </summary>
    [XmlEnumerable(typeof(UserRoleExpansion))]
    public sealed class UserRoleExpansionCollection : IEnumerable<UserRoleExpansion>, IXmlEnumerable
    {
        private readonly Dictionary<Comb, UserRoleExpansion> dictionary = new Dictionary<Comb, UserRoleExpansion>();

        /// <summary>
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((UserRoleExpansion)item);
        }

        /// <summary>
        /// </summary>
        /// <param name="expansion"></param>
        public void Add(UserRoleExpansion expansion)
        {
            ArgumentValidation.CheckNull("expansion", expansion);
            dictionary.Add(expansion.Id, expansion);
        }

        /// <summary>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            return dictionary.Remove(id);
        }

        /// <summary>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return dictionary.ContainsKey(id);
        }

        /// <summary>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public UserRoleExpansion Get(Comb id)
        {
            return dictionary[id];
        }

        IEnumerator<UserRoleExpansion> IEnumerable<UserRoleExpansion>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
