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
using System.Net;
using System.Xml;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DefaultPrincipalItemCollection : IEnumerable<DefaultPrincipalItem>
    {
        private readonly DefaultPrincipals owner;
        private readonly List<DefaultPrincipalItem> list = new List<DefaultPrincipalItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal DefaultPrincipalItemCollection(DefaultPrincipals owner)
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
        public void Add(DefaultPrincipalItem item)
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
        /// 按IP查找项（命中第一项即返回）
        /// </summary>
        /// <param name="address"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryMatch(IPAddress address, out DefaultPrincipalItem item)
        {
            item = null;

            if (address == null)
            {
                return false;
            }

            foreach (DefaultPrincipalItem current in list)
            {
                if (current.Include(address))
                {
                    item = current;
                    return true;
                }
            }

            return false;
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

            XmlNode rootNode = XmlUtil.CreateChildElement(parentNode, nameof(DefaultPrincipals.Items));
            foreach (DefaultPrincipalItem item in this)
            {
                item.Serialize(runningContext, rootNode);
            }
        }

        IEnumerator<DefaultPrincipalItem> IEnumerable<DefaultPrincipalItem>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
