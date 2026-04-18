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
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(HtmlCssStyleProperty))]
    public sealed class HtmlCssStylePropertyCollection : IEnumerable<HtmlCssStyleProperty>, IXmlEnumerable
    {
        private readonly List<HtmlCssStyleProperty> list = new List<HtmlCssStyleProperty>();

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
        /// <param name="property"></param>
        void IXmlEnumerable.Add(object property)
        {
            Add((HtmlCssStyleProperty) property);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        public void Add(HtmlCssStyleProperty property)
        {
            ArgumentValidation.CheckNull(nameof(property), property);
            list.Add(property);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            list.Clear();
        }

        /// <summary>
        /// 获取内嵌样式内容，这里不采用直接写入HtmlWriter的方式。
        /// 对于静态的样式，可以提前计算好内容，一次性全部插入，而不是每次都逐条计算。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        internal string GetStyle(IRunningContext runningContext, HttpRequest httpRequest)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif

            if(list.Count == 0)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach(HtmlCssStyleProperty property in list)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(';');
                }
                property.InternalWrite(runningContext, httpRequest, builder);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<HtmlCssStyleProperty> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
