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
    [SpecialParent(typeof(FormPanel), true)]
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
        /// 此后断行（下一个表单项另起一行）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool BreakAfter
        {
            get;
            set;
        }

        /// <summary>
        /// 断行时填充本行剩余空间的列跨度
        /// </summary>
        internal readonly struct FillSpans
        {
            private FillSpans(bool isAuto)
            {
                IsAuto = isAuto;
                Sm = 0;
                Md = 0;
                Lg = 0;
                Xl = 0;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="isAuto"></param>
            /// <param name="sm"></param>
            /// <param name="md"></param>
            /// <param name="lg"></param>
            /// <param name="xl"></param>
            public FillSpans(bool isAuto, int sm, int md, int lg, int xl)
            {
                IsAuto = isAuto;
                Sm = sm;
                Md = md;
                Lg = lg;
                Xl = xl;
            }

            /// <summary>
            /// 宽度由内容决定，用不带格数的 col 自动吸附本行剩余空间
            /// </summary>
            public static FillSpans Auto => new FillSpans(true);

            /// <summary>
            /// 无需填充
            /// </summary>
            public static FillSpans None => new FillSpans(false);

            /// <summary>
            /// 宽度是否由内容决定
            /// </summary>
            public bool IsAuto
            {
                get;
            }

            /// <summary>
            /// 小屏幕填充跨度
            /// </summary>
            public int Sm
            {
                get;
            }

            /// <summary>
            /// 中屏幕填充跨度
            /// </summary>
            public int Md
            {
                get;
            }

            /// <summary>
            /// 大屏幕填充跨度
            /// </summary>
            public int Lg
            {
                get;
            }

            /// <summary>
            /// 加大屏幕填充跨度
            /// </summary>
            public int Xl
            {
                get;
            }

            /// <summary>
            /// 是否无需呈现填充区
            /// </summary>
            public bool IsEmpty
            {
                get { return !IsAuto && Sm == 0 && Md == 0 && Lg == 0 && Xl == 0; }
            }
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
                ColumnSpans spans = GetColumnSpans();
                object[] cols = new object[] { LayoutUtil.GetColXlCssName(spans.Xl), LayoutUtil.GetColLgCssName(spans.Lg), LayoutUtil.GetColMdCssName(spans.Md), LayoutUtil.GetColSmCssName(spans.Sm) };
                return Css.CssName.ToString(RunningContext, Css.CssName.ToString(RunningContext, cols), base.ExecuteCssName());
            }
        }

        /// <summary>
        /// 获取实际生效的各断点列跨度（1-12格）
        /// </summary>
        /// <returns></returns>
        internal ColumnSpans GetColumnSpans()
        {
            if (ColAuto)
            {
                return ColumnSpans.Auto;
            }

            int xl = ColspanXl, lg = ColspanLg, md = ColspanMd, sm = ColspanSm;
            xl = Math.Min(12, Math.Max(1, xl));
            if (xl == 0)
            {
                // 历史写法：xl 已按不小于 1 处理，本分支实际不会命中，保留以维持原有行为
                xl = Grid12Util.GetColspan(Parent.As<FormPanel>().ItemDefaultColspan);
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
            if (sm <= 0 || sm > 12)
            {
                // GetColSmCssName 对非法值返回 12 格
                sm = 12;
            }
            return new ColumnSpans(false, sm, md, lg, xl);
        }

        /// <summary>
        /// 各断点的列跨度
        /// </summary>
        internal readonly struct ColumnSpans
        {
            private ColumnSpans(bool isAuto)
            {
                IsAuto = isAuto;
                Sm = 0;
                Md = 0;
                Lg = 0;
                Xl = 0;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="isAuto"></param>
            /// <param name="sm"></param>
            /// <param name="md"></param>
            /// <param name="lg"></param>
            /// <param name="xl"></param>
            public ColumnSpans(bool isAuto, int sm, int md, int lg, int xl)
            {
                IsAuto = isAuto;
                Sm = sm;
                Md = md;
                Lg = lg;
                Xl = xl;
            }

            /// <summary>
            /// 宽度由内容决定（col-auto），无法按格数计算
            /// </summary>
            public static ColumnSpans Auto => new ColumnSpans(true);

            /// <summary>
            /// 宽度是否由内容决定
            /// </summary>
            public bool IsAuto
            {
                get;
            }

            /// <summary>
            /// 小屏幕跨度
            /// </summary>
            public int Sm
            {
                get;
            }

            /// <summary>
            /// 中屏幕跨度
            /// </summary>
            public int Md
            {
                get;
            }

            /// <summary>
            /// 大屏幕跨度
            /// </summary>
            public int Lg
            {
                get;
            }

            /// <summary>
            /// 加大屏幕跨度
            /// </summary>
            public int Xl
            {
                get;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            RenderBreakAfterFiller(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            base.RenderOnDesigning(writer);
            RenderBreakAfterFiller(writer);
        }

        /// <summary>
        /// 呈现断行填充区（占满本行剩余空间，使下一个表单项另起一行）
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderBreakAfterFiller(HtmlWriter writer)
        {
            if (!BreakAfter || !Visible)
            {
                return;
            }

            if (!(Parent is FormPanel formPanel))
            {
                return;
            }

            FillSpans fill = formPanel.CalculateBreakAfterFiller(this);
            if (fill.IsEmpty)
            {
                return;
            }

            if (fill.IsAuto)
            {
                // 行宽由内容决定，无法按格数计算，用 col 自动吸附本行剩余空间
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, LayoutCssName.Col));
            }
            else
            {
                List<object> classNames = new List<object>();
                // 手机竖屏时表单项本来独占一行，故基础隐藏，只在需要填充的断点显示
                classNames.Add(DisplayCssName.DNone);
                bool display = false;
                AppendBreakpointClass(classNames, ref display, fill.Sm, LayoutUtil.GetColSmCssName(fill.Sm), DisplayCssName.DSmBlock, DisplayCssName.DSmNone);
                AppendBreakpointClass(classNames, ref display, fill.Md, LayoutUtil.GetColMdCssName(fill.Md), DisplayCssName.DMdBlock, DisplayCssName.DMdNone);
                AppendBreakpointClass(classNames, ref display, fill.Lg, LayoutUtil.GetColLgCssName(fill.Lg), DisplayCssName.DLgBlock, DisplayCssName.DLgNone);
                AppendBreakpointClass(classNames, ref display, fill.Xl, LayoutUtil.GetColXlCssName(fill.Xl), DisplayCssName.DXlBlock, DisplayCssName.DXlNone);
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, classNames.ToArray()));
            }

            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 追加一个断点的列跨度类名与显示类名
        /// </summary>
        /// <param name="classNames">类名集合</param>
        /// <param name="display">当前断点之前的显示状态</param>
        /// <param name="fill">该断点的填充跨度（0表示无需填充）</param>
        /// <param name="colCssName">列跨度类名</param>
        /// <param name="blockCssName">显示类名</param>
        /// <param name="noneCssName">隐藏类名</param>
        private static void AppendBreakpointClass(List<object> classNames, ref bool display, int fill, LayoutCssName colCssName, DisplayCssName blockCssName, DisplayCssName noneCssName)
        {
            bool need = fill > 0;
            if (need)
            {
                classNames.Add(colCssName);
            }
            if (need != display)
            {
                classNames.Add(need ? blockCssName : noneCssName);
                display = need;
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

                writer.AddAttribute(HtmlAttribute.Class, labelRendered ? "col-sm col-form-content" : "col-sm col-form-content col-form-nolabel");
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
