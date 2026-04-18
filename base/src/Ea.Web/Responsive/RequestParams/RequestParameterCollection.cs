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

using Ea.Data;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Responsive.RequestParams
{
    /// <summary>
    /// 请求参数定义
    /// </summary>
    [XmlEnumerable(typeof(RequestParameter), true)]
    public class RequestParameterCollection : AbstractRequestParameterCollection, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly Dictionary<Comb, RequestParameter> idDictionary = new Dictionary<Comb, RequestParameter>();
        private readonly Dictionary<string, RequestParameter> nameDictionary = new Dictionary<string, RequestParameter>();
        private readonly List<RequestParameter> list = new List<RequestParameter>();
        private readonly ResponderExtension owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal RequestParameterCollection(ResponderExtension owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestParameter"></param>
        void IXmlEnumerable.Add(object requestParameter)
        {
            Add((RequestParameter)requestParameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestParameter"></param>
        public void Add(RequestParameter requestParameter)
        {
            ArgumentValidation.CheckNull(nameof(requestParameter), requestParameter);
            ArgumentValidation.CheckEmpty(nameof(requestParameter.Name), requestParameter.Name);

            requestParameter.Parent = owner;
            idDictionary.Add(requestParameter.Id, requestParameter);
            nameDictionary.Add(requestParameter.Name, requestParameter);
            list.Add(requestParameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            RequestParameter requestParameter;
            if (idDictionary.TryGetValue(id, out requestParameter))
            {
                if (requestParameter.IsInbuilt)
                {
                    throw new NotSupportedException("Cannot delete inbuilt parameter.");
                }

                list.Remove(requestParameter);
                idDictionary.Remove(id);
                nameDictionary.Remove(requestParameter.Name);
                requestParameter.Parent = null;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return idDictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public RequestParameter Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public RequestParameter Get(string name)
        {
            return nameDictionary[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public RequestParameter NullSafeGet(string name)
        {
            RequestParameter requestParameter;
            return nameDictionary.TryGetValue(name, out requestParameter) ? requestParameter : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestParameter"></param>
        /// <returns></returns>
        public bool TryGet<T>(Comb id, out T requestParameter) where T: RequestParameter
        {
            RequestParameter _requestParameter;
            if(idDictionary.TryGetValue(id, out _requestParameter))
            {
                requestParameter = (T)_requestParameter;
                return true;
            }
            requestParameter = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="requestParameter"></param>
        /// <returns></returns>
        public bool TryGet(string name, out RequestParameter requestParameter)
        {
            return nameDictionary.TryGetValue(name, out requestParameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetCandidateName()
        {
            string name;
            int counter = 0;
            do
            {
                name = String.Format("p{0}", counter++);
            } while (owner.Responder.Mold.QueryStrings.Contains(name) || nameDictionary.ContainsKey(name));
            return name;
        }

        /// <summary>
        /// 执行改名
        /// </summary>
        /// <param name="oldName"></param>
        /// <param name="newName"></param>
        internal void ChangeName(string oldName, string newName)
        {
            RequestParameter requestParameter = nameDictionary[oldName];
            nameDictionary.Remove(oldName);
            nameDictionary.Add(newName, requestParameter);
        }

        #region 初始化数据资源

        /// <summary>
        /// 初始化数据资源
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataResource"></param>
        internal void InternalInitialize(IRunningContext runningContext, DataResource dataResource)
        {
            foreach (RequestParameter requestParameter in list)
            {
                requestParameter.InternalInitialize(runningContext, dataResource);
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
            foreach(RequestParameter requestParameter in this)
            {
                if (requestParameter.TryGetValue(runningContext, httpContext, out itemValue))
                {
                    expressionContext.Parameters.Set(requestParameter.DataItemResource.GlobalName, itemValue);
                }
                else
                {
                    if (requestParameter.IsRequired)
                    {
                        throw new ValidatingException($"{requestParameter.Name} is required.");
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
        public void InitializeDataContext(IRunningContext runningContext, DataContext dataContext, HttpContext httpContext)
        {
            object itemValue;
            foreach (RequestParameter requestParameter in this)
            {
                if (requestParameter.TryGetValue(runningContext, httpContext, out itemValue))
                {
                    DataItemResource dir = requestParameter.DataItemResource;
                    dataContext.Set(dir.Type, dir.ItemKey, itemValue);
                }
                else
                {
                    if (requestParameter.IsRequired)
                    {
                        throw new ValidatingException($"{requestParameter.Name} is required.");
                    }
                }
            }
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IEnumerator<RequestParameter> GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }

        #endregion
    }
}
