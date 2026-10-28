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

using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive.RequestParams;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public sealed class QueryStringCollection: IEnumerable<QueryString>
    {
        private readonly Dictionary<string, QueryString> dictionary = new Dictionary<string, QueryString>();
        private readonly bool isRequired;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderType"></param>
        public QueryStringCollection( Type responderType )
        {
            foreach ( QueryStringAttribute attr in responderType.GetCustomAttributes( typeof( QueryStringAttribute ), true ) )
            {
                dictionary.Add( attr.Name, new QueryString( attr.Name, attr.NetType, attr.Length, attr.Precision, attr.Scale, attr.IsRequired, attr.CommentRes ) );
                isRequired = isRequired || attr.IsRequired;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        internal QueryString Get(string name)
        {
            return dictionary[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="queryString"></param>
        /// <returns></returns>
        internal bool TryGet(string name, out QueryString queryString)
        {
            return dictionary.TryGetValue(name, out queryString);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRequired
        {
            get { return isRequired; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            return name != null && dictionary.ContainsKey(name);
        }

        #region 初始化数据资源

        /// <summary>
        /// 初始化数据资源
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderMold"></param>
        /// <param name="dataResource"></param>
        internal void InternalInitialize(Kernel kernel, ResponderMold responderMold, DataResource dataResource)
        {
            foreach (QueryString queryString in this)
            {
                queryString.InternalInitialize(kernel, responderMold, dataResource);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="expressionContext"></param>
        public void InitializeExpressionContext(IRunningContext runningContext, HttpContext httpContext, ExpressionContext expressionContext)
        {
            object itemValue;
            foreach (QueryString queryString in this)
            {
                if (queryString.TryGetValue(runningContext, httpContext, out itemValue))
                {
                    DataItemResource dataItemResource = queryString.DataItemResource;
                    expressionContext.Parameters.Set(dataItemResource.GlobalName, itemValue);
                }
                else
                {
                    if (queryString.IsRequired)
                    {
                        throw new ValidatingException($"{queryString.Name} is required.");
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataContext"></param>
        /// <param name="httpContext"></param>
        internal void InitializeDataContext(IRunningContext runningContext, DataContext dataContext, HttpContext httpContext)
        {
            foreach (QueryString queryString in this)
            {
                object itemValue;
                if (queryString.TryGetValue(runningContext, httpContext, out itemValue) && itemValue != null)
                {
                    DataItemResource dir = queryString.DataItemResource;
                    dataContext.Set(dir.Type, dir.ItemKey, itemValue);
                }
                else
                {
                    if (queryString.IsRequired)
                    {
                        throw new ValidatingException($"{queryString.Name} is required.");
                    }
                }
            }
        }

        #region IEnumerable<QueryString> 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<QueryString> GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion
    }
}
