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
using Ea.Data.Primitive;
using Ea.Globalization;
using Microsoft.AspNetCore.Http;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class QueryString
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="netType"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        /// <param name="isRequired"></param>
        /// <param name="commentRes"></param>
        internal QueryString(string name, Type netType, int length, byte precision, byte scale, bool isRequired, string commentRes)
        {
            Name = name;
            NetType = netType;
            Length = length;
            Precision = precision;
            Scale = scale;
            IsRequired = isRequired;

            DataType = DataTypeFactory.Instance.Get(netType, length, precision, scale);
            EscapedName = DataItemResource.EscapeKey(name);
            CommentRes = commentRes;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EscapedName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type NetType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Length
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Precision
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public byte Scale
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRequired
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataType DataType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CommentRes
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        internal DataItemResource DataItemResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderMold"></param>
        /// <param name="dataResource"></param>
        internal void InternalInitialize(Kernel kernel, ResponderMold responderMold, DataResource dataResource)
        {
            DataItemResource dataItemResource = DataItemResource.Create(DataType.NetType, false, responderMold.Id, EscapedName);
            string comment = GetComment(kernel, responderMold.Type);
            if (comment != null)
            {
                dataItemResource.AddDisplayName(comment);
            }
            else
            {
                dataItemResource.AddDisplayName(new FormatMultilingualText(UsualTextTemplate.RequestParameter0, new PlainMultilingualText(Name)));
            }
            
            DataItemResource = dataItemResource;
            dataResource.Items.Add(DataItemResource);
        }

        /// <summary>
        /// 获取备注
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderType"></param>
        /// <returns></returns>
        public string GetComment(Kernel kernel, Type responderType)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            if (String.IsNullOrEmpty(CommentRes))
            {
                return null;
            }

            return kernel.Resource.GetString(responderType.Assembly, CommentRes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public string GetDesignDisplayName(IRunningContext runningContext, Responder responder)
        {
            Kernel kernel = runningContext.Kernel;

            List<string> names = new();

            names.Add(Name);

            BaseType baseType = BaseTypeUtil.GetBaseType(NetType);
            if (baseType != BaseType.Other)
            {
                names.Add(kernel.Resource.GetString(baseType));
            }
            else
            {
                names.Add(kernel.Resource.GetString(NetType) ?? NetType.Name);
            }

            string comment = GetComment(runningContext.Kernel, responder.Mold.Type);
            if (!string.IsNullOrEmpty(comment))
            {
                names.Add(comment);
            }

            return CUtil.Join(names, " | ");
        }

        /// <summary>
        /// 
        /// </summary>
        public bool TryGetValue(IRunningContext runningContext, HttpContext httpContext, out object value)
        {
            if (httpContext.Request.Query.TryGetString(Name, out string valueString))
            {
                value = runningContext.Kernel.Plain.Deserialize(NetType, valueString);
                return true;
            }

            if (IsRequired)
            {
                throw new WebException($"Web parameter \"{Name}\" is required.");
            }

            value = null;
            return false;
        }
    }
}
