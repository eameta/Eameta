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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(HtmlCssStylePropertyGroup))]
    public sealed class HtmlCssStylePropertyGroupCollection: IEnumerable<HtmlCssStylePropertyGroup>, IXmlEnumerable
    {
        private readonly Dictionary<Comb, HtmlCssStylePropertyGroup> dictionary = new Dictionary<Comb, HtmlCssStylePropertyGroup>();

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
        /// <param name="id"></param>
        /// <returns></returns>
        public HtmlCssStylePropertyGroup Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((HtmlCssStylePropertyGroup) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        public void Add(HtmlCssStylePropertyGroup group)
        {
            ArgumentValidation.CheckNull(nameof(group), group);
            dictionary.Add(group.Id, group);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            dictionary.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<HtmlCssStylePropertyGroup> IEnumerable<HtmlCssStylePropertyGroup>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
