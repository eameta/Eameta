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

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class XmlEnumerableAttribute: Attribute
    {
        private readonly Type type;
        private readonly bool inherit;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public XmlEnumerableAttribute( Type type )
            : this( type, false )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="inherit"></param>
        public XmlEnumerableAttribute( Type type, bool inherit )
        {
            this.type = type;
            this.inherit = inherit;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 是否包含继承类
        /// </summary>
        public bool Inherit
        {
            get { return inherit; }
        }
    }
}
