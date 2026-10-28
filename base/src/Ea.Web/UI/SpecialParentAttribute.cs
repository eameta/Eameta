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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public sealed class SpecialParentAttribute: Attribute
    {
        /// <summary>
        /// 无任何父控件（只能为根控件）
        /// </summary>
        public SpecialParentAttribute()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="inherited"></param>
        public SpecialParentAttribute(Type type, bool inherited)
        {
            Type = type;
            Inherited = inherited;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Inherited
        {
            get;
        }
    }
}
