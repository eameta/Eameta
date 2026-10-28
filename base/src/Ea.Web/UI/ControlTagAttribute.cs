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
    /// 控件标签（用于控件分类）
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class ControlTagAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        public ControlTagAttribute(ControlTag tag)
        {
            Tag = tag;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="subtag"></param>
        public ControlTagAttribute(ControlTag tag, string subtag)
        {
            Tag = tag;
            Subtag = subtag;
        }

        /// <summary>
        /// 标准名
        /// </summary>
        public ControlTag Tag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Subtag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return StringPool.Intern(string.IsNullOrEmpty(Subtag) ? Tag.ToString() : $"{Tag}.{Subtag}");
        }
    }
}
