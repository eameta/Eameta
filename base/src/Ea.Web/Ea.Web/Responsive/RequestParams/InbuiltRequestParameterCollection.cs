using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Responsive.RequestParams
{
    /// <summary>
    /// 内嵌请求参数定义
    /// </summary>
    public class InbuiltRequestParameterCollection : AbstractRequestParameterCollection
    {
        private readonly Dictionary<string, RequestParameter> nameDictionary = new Dictionary<string, RequestParameter>();
        private List<RequestParameter> list = new List<RequestParameter>();
        private readonly ResponderExtension owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal InbuiltRequestParameterCollection(ResponderExtension owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestParameter"></param>
        public void Add(RequestParameter requestParameter)
        {
            ArgumentValidation.CheckNull("requestParameter", requestParameter);
            ArgumentValidation.CheckEmpty("requestParameter.Name", requestParameter.Name);

            requestParameter.Parent = owner;
            nameDictionary.Add(requestParameter.Name, requestParameter);
            list.Add(requestParameter);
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
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            return nameDictionary.ContainsKey(name);
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            foreach (RequestParameter requestParameter in list)
            {
                //requestQueryParameter.InternalInitialize(runningContext);
            }
        }

        #endregion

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
    }
}
