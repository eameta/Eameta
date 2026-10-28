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

using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面类型特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class PageTypeAttribute: Attribute
    {
        /// <summary>
        /// 页面类型特征
        /// </summary>
        /// <param name="defaultType"></param>
        /// <param name="formType"></param>
        public PageTypeAttribute(PageType defaultType, FormType formType)
        {
            DefaultType = defaultType;
            FormType = formType;
        }

        /// <summary>
        /// 默认页面类型
        /// </summary>
        public PageType DefaultType
        {
            get;
        }

        /// <summary>
        /// 表单类型
        /// </summary>
        public FormType FormType
        {
            get;
        }

        /// <summary>
        /// 是否禁用CSS
        /// </summary>
        public bool DisableCss
        {
            get;
            set;
        }

        /// <summary>
        /// 是否禁用JS
        /// </summary>
        public bool DisableJs
        {
            get;
            set;
        }

        /// <summary>
        /// 是否禁用设计入口
        /// </summary>
        public bool DisableDesignEntry
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public PageStyle PageStyle
        {
            get;
            set;
        } = PageStyle.Fluid;

        /// <summary>
        /// 
        /// </summary>
        public NullableBoolean EnableDataIsland
        {
            get;
            set;
        }

        /// <summary>
        /// 在新窗口打开
        /// </summary>
        public bool NewWindow
        {
            get;
            set;
        }
    }
}
