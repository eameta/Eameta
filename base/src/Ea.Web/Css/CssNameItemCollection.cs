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
using System.Diagnostics;
using System.Text;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(CssNameItem), true)]
    public sealed class CssNameItemCollection : IEnumerable<CssNameItem>, IXmlEnumerable
    {
        private readonly HashSet<CssNameItem> hashSet = new HashSet<CssNameItem>();
        private readonly List<CssNameItem> list = new List<CssNameItem>();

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
        /// <param name="index"></param>
        /// <returns></returns>
        public CssNameItem this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((CssNameItem) item);
        }

        /// <summary>
        /// 加入项，忽略相同项
        /// </summary>
        /// <param name="item"></param>
        internal void Add(CssNameItem item)
        {
#if DEBUG
            Debug.AssertIsNotNull(item);
#endif
            if (hashSet.Contains(item))
            {
                // 忽略相同项
                return;
            }

            hashSet.Add(item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        internal bool Contains(CssNameItem item)
        {
#if DEBUG
            Debug.AssertIsNotNull(item);
#endif
            return hashSet.Contains(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        internal void Remove(CssNameItem item)
        {
#if DEBUG
            Debug.AssertIsNotNull(item);
#endif
            if (!hashSet.Contains(item))
            {
                return;
            }

            hashSet.Remove(item);
            list.Remove(item);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            hashSet.Clear();
            list.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        internal string Execute(IRunningContext runningContext, Control control)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(control);
#endif

            StringBuilder builder = new StringBuilder();
            bool first = true;
            bool firstPreconditionDesigning = true;
            foreach(CssNameItem item in this)
            {
                if (item.Precondition != null)
                {
                    if (control.IsDesigningControl)
                    {
                        // 避免在设计时调用数据上下文，为了避免无样式，默认让一个条件为真
                        if (firstPreconditionDesigning)
                        {
                            firstPreconditionDesigning = false;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
                    {
                        ExpressionContext expressionContext = control.CreateExpressionContext();
                        if (!item.Precondition.Evaluate<bool>(runningContext, expressionContext))
                        {
                            continue;
                        }
                    }
                }

                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(' ');
                }
                builder.Append(item.Execute(runningContext, control));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<CssNameItem> GetEnumerator()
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
