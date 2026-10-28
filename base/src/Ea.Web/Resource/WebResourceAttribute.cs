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
using System.Text;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public abstract class WebResourceAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="contentType"></param>
        /// <param name="readerType"></param>
        /// <param name="isVirtual"></param>
        public WebResourceAttribute(string resourceName, string contentType, Type readerType, bool isVirtual)
        {
            ResourceName = resourceName;
            ContentType = contentType;
            ReaderType = readerType;
            IsVirtual = isVirtual;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ContentType
        {
            get;
        }

        /// <summary>
        /// 资源读取器类型，实现 <see cref="IResourceReader"/> 接口。
        /// </summary>
        public Type ReaderType
        {
            get;
        }

        /// <summary>
        /// 是否为虚拟资源（虚拟资源内容为运行时产生）
        /// </summary>
        public bool IsVirtual
        {
            get;
        }
    }
}
