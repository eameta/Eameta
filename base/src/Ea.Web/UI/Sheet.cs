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

using Ea.UI;
using Ea.Web.Css;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Children(typeof(FormGroup), true)]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("8e056d03-efcf-42fa-8c29-63a1d56a2c3a")] //036d058ecfeffa428c2963a1d56a2c3a
    public sealed class Sheet: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public Sheet() : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 表单项默认跨度
        /// </summary>
        [XmlIgnoreValue(Grid12Colspan.Auto)]
        public Grid12Colspan ItemDefaultColspan
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            foreach (Control child in Controls)
            {
                if (child is FormGroup formGroup)
                {
                    formGroup.EnsureVisible();
                }
            }
        }

        /// <summary>
        /// 获取最小项跨度
        /// </summary>
        /// <returns></returns>
        public int GetMinItemColspan()
        {
            if (Controls.Count > 0)
            {
                int min = 12;
                foreach (Control child in Controls)
                {
                    if (child is FormGroup formGroup)
                    {
                        min = Math.Min(min, formGroup.ColspanXl);
                    }
                }
                return min;
            }
            return Grid12Util.GetColspan(ItemDefaultColspan);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void OnCssNameCreated(CssName value)
        {
            base.OnCssNameCreated(value);
            if (!value.Contains(LayoutCssName.Row))
            {
                value.Add(LayoutCssName.Row);
            }
        }
    }
}
