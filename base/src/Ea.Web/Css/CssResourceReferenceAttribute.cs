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

namespace Ea.Web.Css
{
    /// <summary>
    /// Css样式资源引用特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public sealed class CssResourceReferenceAttribute: Attribute
    {
        private readonly string resourceName;
        private readonly Type sourceType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        public CssResourceReferenceAttribute(string resourceName)
        {
            this.resourceName = resourceName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="sourceType"></param>
        public CssResourceReferenceAttribute(string resourceName, Type sourceType)
        {
            this.resourceName = resourceName;
            this.sourceType = sourceType;
        }

        /// <summary>
        /// 资源所属的程序集中的任意代表类型（为空时取特征修饰的当前类型）
        /// </summary>
        public Type SourceType
        {
            get { return sourceType; }
        }

        /// <summary>
        /// 资源名称
        /// </summary>
        public string ResourceName
        {
            get { return resourceName; }
        }
    }
}
