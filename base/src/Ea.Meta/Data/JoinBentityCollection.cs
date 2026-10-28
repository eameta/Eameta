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

using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(JoinBentity))]
    public sealed class JoinBentityCollection : IEnumerable<JoinBentity>, IXmlEnumerable
    {
        private readonly Dictionary<string, JoinBentity> dictionary = new Dictionary<string, JoinBentity>();

        /// <summary>
        /// 
        /// </summary>
        public JoinBentity Owner
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="join"></param>
        /// <returns></returns>
        public bool Contains(string join)
        {
            ArgumentValidation.CheckNull(nameof(join), join);
            return dictionary.ContainsKey(join);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinBentity"></param>
        public void Add(JoinBentity joinBentity)
        {
            ArgumentValidation.CheckNull(nameof(joinBentity), joinBentity);
            joinBentity.Parent = Owner;
            dictionary.Add(joinBentity.Join, joinBentity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((JoinBentity)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="join"></param>
        /// <returns></returns>
        public bool Remove(string join)
        {
            ArgumentValidation.CheckNull(nameof(join), join);
            return dictionary.Remove(join);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="join"></param>
        /// <returns></returns>
        public JoinBentity Get(string join)
        {
            ArgumentValidation.CheckNull(nameof(join), join);
            return dictionary[join];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<JoinBentity> IEnumerable<JoinBentity>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
