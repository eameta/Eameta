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
using Ea.Expressive;
using Ea.Meta;
using Ea.Web.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive.RequestParams
{
    /// <summary>
    /// 请求查询参数
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class RequestParameter<T>: RequestParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type DataNetType
        {
            get { return typeof(T); }
        }
    }

    /// <summary>
    /// 请求查询参数
    /// </summary>
    public abstract class RequestParameter: SecondaryMetaModelWithCombIdentified
    {
        string name;

        /// <summary>
        /// 参数名
        /// </summary>
        public string Name
        {
            get { return name; }
            set
            {
                ArgumentValidation.CheckEmpty(nameof(value), value);

                if (Parent == null)
                {
                    name = value;
                    return;
                }

                // 处理改名问题
                if (Parent.Responder.Mold.QueryStrings.Contains(value))
                {
                    throw new ArgumentException(String.Format("Request Parameter name \"{0}\" is duplicated.", value));
                }
                string oldName = name;
                name = value;
                Parent.RequestParameters.ChangeName(oldName, name);
            }
        }

        /// <summary>
        /// 内嵌参数（不能设计）
        /// </summary>
        [XmlIgnore]
        public bool IsInbuilt
        {
            get;
            internal set;
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public abstract DataType DataType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract Type DataNetType
        {
            get;
        }

        /// <summary>
        /// 是否为必须
        /// </summary>
        public bool IsRequired
        {
            get;
            set;
        }

        /// <summary>
        /// 默认值
        /// </summary>
        public Expression DefaultValueExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 是否支持链接传参
        /// </summary>
        public bool IsSupportQueryString
        {
            get;
            set;
        }

        /// <summary>
        /// 是否支持表单传参
        /// </summary>
        public bool IsSupportForm
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataItemResource DataItemResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public object GetValue(IRunningContext runningContext, HttpContext httpContext)
        {
            if (IsSupportQueryString)
            {
                if (httpContext.Request.Query.TryGetString(Name, out string valueString))
                {
                    return runningContext.Kernel.Plain.Deserialize(DataNetType, valueString);
                }
            }

            if (IsSupportForm)
            {
                if (httpContext.Request.Form.TryGetString(Name, out string valueString))
                {
                    return runningContext.Kernel.Plain.Deserialize(DataNetType, valueString);
                }
            }

            if (IsRequired)
            {
                throw new ArgumentException(string.Format(Resources.Ex_Ea_Web_RequestNameValueAccessObject_NotFound, Name));
            }

            if (!Expression.IsNullOrEmpty(DefaultValueExpression))
            {
                return DefaultValueExpression.Evaluate(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext)), DataNetType);
            }

            // 采用数据类型的默认值
            return DataType.DefaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataResource"></param>
        internal void InternalInitialize(IRunningContext runningContext, DataResource dataResource)
        {
            DataItemResource = DataItemResource.Create(DataType.NetType, false, Parent.ResponderId, Name)
                .AddDisplayName(ModelComment)
                .AddSpec(typeof(DataType), DataType);
            dataResource.Items.Add(DataItemResource);
        }

        /// <summary>
        /// 
        /// </summary>
        public ResponderExtension Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            List<string> names = new ();

            names.Add(Name);
            names.Add(DataType.ToString());

            if (!string.IsNullOrEmpty(ModelComment))
            {
                names.Add(ModelComment);
            }

            return CUtil.Join(names, " | ");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ResponderExtension.RequestParameters), Id);
        }
    }
}
