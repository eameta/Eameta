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
using Ea.Globalization;
using Ea.Net;
using Ea.UI;
using Ea.Web.Data;
using Ea.Web.Data.Field;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 表单组
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [SpecialParent(typeof(Sheet), true)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("a7d77403-8732-4411-a225-dd84413a621d")] //0374d7a732871144a225dd84413a621d
    public class FormGroup: AbstractHtmlElementControl
    {
        private readonly Control labelContainer;
        private readonly Control bodyContainer;

        /// <summary>
        /// 
        /// </summary>
        public FormGroup()
            : base(HtmlTag.Div)
        {
            Controls.Add(labelContainer = new Control());
            Controls.Add(bodyContainer = new Control());
        }

        /// <summary>
        /// 标签区
        /// </summary>
        [Children]
        public ControlCollection Label
        {
            get { return labelContainer.Controls; }
        }

        /// <summary>
        /// 标签文字
        /// </summary>
        public AbstractText LabelText
        {
            get;
            set;
        }

        /// <summary>
        /// 标签是否隐藏
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool LabelIsHidden
        {
            get;
            set;
        }

        /// <summary>
        /// 主体区
        /// </summary>
        [Children]
        public ControlCollection Body
        {
            get { return bodyContainer.Controls; }
        }

        /// <summary>
        /// 是否加上包装
        /// </summary>
        public bool? BodyIsWrap
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool ColAuto
        {
            get;
            set;
        }

        /// <summary>
        /// 列跨度（针对桌面大屏幕）
        /// </summary>
        [XmlIgnoreValue(0)]
        [PropertyDesigner(DataType2 = typeof(HtmlSelect<>), Int32Usuals = new int[] { 0, 1, 2, 3, 4, 6, 12}, Int32LowerLimit = 1, Int32UpperLimit = 12)]
        public int ColspanXl
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public FormGroup SetColspanXl(int value)
        {
            ColspanXl = value;
            return this;
        }

        /// <summary>
        /// 列跨度（针对桌面屏幕）
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(0)]
        [PropertyDesigner(DataType2 = typeof(HtmlSelect<>), Int32Usuals = new int[] { 0, 1, 2, 3, 4, 6, 12 }, Int32LowerLimit = 1, Int32UpperLimit = 12)]
        public int ColspanLg
        {
            get;
            set;
        }

        /// <summary>
        /// 列跨度（针对平板屏幕）
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(0)]
        [PropertyDesigner(DataType2 = typeof(HtmlSelect<>), Int32Usuals = new int[] { 0, 1, 2, 3, 4, 6, 12 }, Int32LowerLimit = 1, Int32UpperLimit = 12)]
        public int ColspanMd
        {
            get;
            set;
        }

        /// <summary>
        /// 列跨度（针对手机屏幕）
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(0)]
        [PropertyDesigner(DataType2 = typeof(HtmlSelect<>), Int32Usuals = new int[] { 0, 1, 2, 3, 4, 6, 12 }, Int32LowerLimit = 1, Int32UpperLimit = 12)]
        public int ColspanSm
        {
            get;
            set;
        }

        /// <summary>
        /// 确保计算可见性
        /// </summary>
        public virtual void EnsureVisible()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string ExecuteCssName()
        {
            if (ColAuto)
            {
                return Css.CssName.ToString(RunningContext, LayoutCssName.ColAuto, base.ExecuteCssName());
            }
            else
            {
                int xl = ColspanXl, lg = ColspanLg , md = ColspanMd, sm = ColspanSm;
                xl = Math.Min(12, Math.Max(1, xl));
                if (xl == 0)
                {
                    xl = Grid12Util.GetColspan(Parent.As<Sheet>().ItemDefaultColspan);
                }
                int defaultLg, defaultMd, defaultSm;
                LayoutUtil.CalculateMediaCols(xl, out defaultLg, out defaultMd, out defaultSm);
                if (lg <= 0 || lg > 12)
                {
                    lg = defaultLg;
                }
                if (md <= 0 || md > 12)
                {
                    md = defaultMd;
                }

                object[] cols = new object[] { LayoutUtil.GetColXlCssName(xl), LayoutUtil.GetColLgCssName(lg), LayoutUtil.GetColMdCssName(md), LayoutUtil.GetColSmCssName(sm) };
                return Css.CssName.ToString(RunningContext, Css.CssName.ToString(RunningContext, cols), base.ExecuteCssName());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "row g-2");
            writer.RenderBeginTag(HtmlTag.Div);
            try
            {
                bool labelRendered = RenderLabel(writer);

                writer.AddAttribute(HtmlAttribute.Class, labelRendered ? "col-sm" : "col-sm col-form-nolabel");
                writer.RenderBeginTag(HtmlTag.Div);

                try
                {
                    bool bodyIsWrap = true;
                    if (BodyIsWrap.HasValue)
                    {
                        bodyIsWrap = BodyIsWrap.Value;
                    }
                    else
                    {
                        // 子控件仅有一个，且IFormControl或InputGroup
                        if (Body.Count == 1)
                        {
                            Control bodyControl = Body[0];
                            if (bodyControl is IFormControl || (bodyControl is AbstractHtmlElementControl element && element.CssName.Contains(InputGroupCssName.InputGroup)))
                            {
                                bodyIsWrap = false;
                            }
                        }
                    }

                    if (bodyIsWrap)
                    {
                        writer.AddAttribute(HtmlAttribute.Class, "form-control-plaintext");
                        writer.RenderBeginTag(HtmlTag.Div);
                    }

                    foreach (Control child in Body)
                    {
                        child.RenderControl(writer);
                    }

                    if (bodyIsWrap)
                    {
                        writer.RenderEndTag();
                    }
                }
                finally
                {
                    writer.RenderEndTag();
                }
            }
            finally
            {
                writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <returns>是否呈现</returns>
        private bool RenderLabel(HtmlWriter writer)
        {
            if (LabelIsHidden)
            {
                return false;
            }

            string cssName;
            if (ColAuto)
            {
                cssName = "col-auto col-form-label ";
            }
            else
            {
                cssName = "col-form-label ";
            }
            cssName += LabelCssName;
            writer.AddAttribute(HtmlAttribute.Class, cssName);
            writer.RenderBeginTag(HtmlTag.Label);
            OnRenderingLabelSpanTag(writer);
            writer.RenderBeginTag(HtmlTag.Span);
            try
            {
                if (Label.Count > 0)
                {
                    foreach (Control child in Label)
                    {
                        child.RenderControl(writer);
                    }
                }
                else
                {
                    if (LabelText != null)
                    {
                        HttpUtil.HtmlEncode(LabelText.Get(RunningContext), writer);
                    }
                    else
                    {
                        RenderWhenLabelEmpty(writer);
                    }
                }
            }
            finally
            {
                // </span>
                writer.RenderEndTag();
                // </label>
                writer.RenderEndTag();
            }

            return true;
        }

        /// <summary>
        /// 标签类名
        /// </summary>
        protected virtual string LabelCssName
        {
            get => null;
        }

        /// <summary>
        /// 呈现Label下的Spans标签前调用
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void OnRenderingLabelSpanTag(HtmlWriter writer)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderWhenLabelEmpty(HtmlWriter writer)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void OnCssNameCreated(Css.CssName value)
        {
            base.OnCssNameCreated(value);
            if (!ColAuto)
            {
                value.Add(FormCssName.FormGroup);
            }
        }

        #region 获取友好名称（用于设计辅助）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetFriendlyName(IRunningContext runningContext)
        {
            StringBuilder builder = new();

            // 优先用设计标题
            if (!string.IsNullOrEmpty(DesignTitle))
            {
                return DesignTitle;
            }

            // 字段
            if (this is BfieldFormGroup bfieldFormGroup)
            {
                try
                {
                    Bentity bentity = GetBentity(bfieldFormGroup.EntityName);
                    Bfield bfield = bentity.Get(bfieldFormGroup.BfieldName);
                    return $"{bfield.GetFullDisplayName(runningContext)}{bfield.Name}";
                }
                catch (Exception ex)
                {
                    return Formatter.String(runningContext.Kernel, UsualTextTemplate.Exception0, ex.Message);
                }
            }

            // 直接标签文字
            if (LabelText != null)
            {
                builder.Append(LabelText.Get(runningContext));
                if (builder.Length > 0)
                {
                    return builder.ToString();
                }
            }

            // 标签控件
            foreach (Control labelChild in Label)
            {
                RetrieveFriendlyName(runningContext, builder, labelChild);
                if (builder.Length > 0)
                {
                    return builder.ToString();
                }
            }

            // 表体
            foreach (Control bodyChild in Body)
            {
                RetrieveFriendlyName(runningContext, builder, bodyChild);
                if (builder.Length > 0)
                {
                    return builder.ToString();
                }
            }

            return Formatter.String(Kernel, UsualTextTemplate.Column0, Parent.Controls.IndexOf(this) + 1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        /// <param name="control"></param>
        private static void RetrieveFriendlyName(IRunningContext runningContext, StringBuilder builder, Control control)
        {
            if (control is HtmlText htmlText)
            {
                builder.Append(htmlText.Value.Get(runningContext));
                return;
            }

            if (!string.IsNullOrEmpty(control.DesignTitle))
            {
                // 优先用设计标题
                builder.Append(control.DesignTitle);
                return;
            }
            else if (control is IBfieldControl bfieldControl)
            {
                // 针对表头中含有业务元素排序控件的情况做特殊处理
                try
                {
                    Bfield bfield = runningContext.Service<IBentityService>().Get(bfieldControl.EntityName).Get(bfieldControl.BfieldName);
                    builder.Append(bfield.GetDesigningDisplayName(runningContext));
                }
                catch
                {
                    // 忽略错误
                    builder.Append(bfieldControl.EntityName)
                       .Append(".")
                       .Append(bfieldControl.BfieldName);
                }
                return;
            }

            if (control is AbstractHtmlContainerElementControl containerElementControl && containerElementControl.Content != null)
            {
                builder.Append(containerElementControl.Content.Get(runningContext));
                if (builder.Length > 0)
                {
                    return;
                }
            }

            foreach (Control child in control.Controls)
            {
                RetrieveFriendlyName(runningContext, builder, child);
                if (builder.Length > 0)
                {
                    return;
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contentControl"></param>
        /// <returns></returns>
        public static bool IsWrapFieldset(Control contentControl)
        {
            return contentControl is ChildBfieldView || contentControl is ChildBfieldDynamicTable;
        }
    }
}
