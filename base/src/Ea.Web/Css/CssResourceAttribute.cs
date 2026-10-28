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
using Ea.Web.Resource;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
    public class CssResourceAttribute : WebResourceAttribute
    {
        private const string CONTENT_TYPE = "text/css";

        private readonly CssType type;
        private readonly string[] requires;
        private string[] children;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        public CssResourceAttribute(string resourceName)
            : this(resourceName, CssType.Private, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="type"></param>
        /// <param name="requires"></param>
        public CssResourceAttribute(string resourceName, CssType type, string[] requires)
            : base(resourceName, CONTENT_TYPE, typeof(CssResourceReader), false)
        {
            this.type = type;
            this.requires = requires;
        }

        /// <summary>
        /// 
        /// </summary>
        public CssType Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] Requires
        {
            get { return requires; }
        }

        /// <summary>
        /// 子样式
        /// </summary>
        public string[] Children
        {
            get { return children; }
            set { children = value; }
        }
    }
}