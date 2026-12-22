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
    /// 表单项面板：表单项的行容器
    /// </summary>
    [XmlSerializable]
    [Children(typeof(FormGroup), true)]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("8e056d03-efcf-42fa-8c29-63a1d56a2c3a")] //036d058ecfeffa428c2963a1d56a2c3a
    public sealed class FormPanel: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public FormPanel() : base(HtmlTag.Div)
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
        /// 计算指定表单项之后的断行填充跨度
        /// </summary>
        /// <param name="target">要断行的表单项</param>
        /// <returns>各断点需要填充的跨度；无需填充时返回 FillSpans.None</returns>
        internal FormGroup.FillSpans CalculateBreakAfterFiller(FormGroup target)
        {
            if (target == null || !ReferenceEquals(target.Parent, this))
            {
                return FormGroup.FillSpans.None;
            }

            // 各断点的行内已用格数（浏览器按实际列宽自动换行）
            int sm = 0, md = 0, lg = 0, xl = 0;
            bool isAuto = false;
            foreach (Control child in Controls)
            {
                if (!(child is FormGroup formGroup) || !formGroup.Visible)
                {
                    continue;
                }

                FormGroup.ColumnSpans spans = formGroup.GetColumnSpans();
                if (spans.IsAuto)
                {
                    // 行宽由内容决定，无法继续按格数累计
                    isAuto = true;
                }
                else
                {
                    sm = Grid12Util.AdvanceLineColspan(sm, spans.Sm);
                    md = Grid12Util.AdvanceLineColspan(md, spans.Md);
                    lg = Grid12Util.AdvanceLineColspan(lg, spans.Lg);
                    xl = Grid12Util.AdvanceLineColspan(xl, spans.Xl);
                }

                if (formGroup == target)
                {
                    if (isAuto)
                    {
                        return FormGroup.FillSpans.Auto;
                    }
                    return new FormGroup.FillSpans(false,
                        Grid12Util.GetFillerColspan(sm),
                        Grid12Util.GetFillerColspan(md),
                        Grid12Util.GetFillerColspan(lg),
                        Grid12Util.GetFillerColspan(xl));
                }

                if (formGroup.BreakAfter)
                {
                    // 断行项之后从新行起算
                    sm = md = lg = xl = 0;
                }
            }

            return FormGroup.FillSpans.None;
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
