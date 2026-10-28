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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Web.Css;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Fieldset)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("add77403-d0cc-4e4b-83ae-acd03d024590")] //0374d7adccd04b4e83aeacd03d024590
    public sealed class HtmlFieldset : AbstractHtmlElementControl
    {
        private const string CSS_TOOLBAR = "toolbar";

        private readonly Control legendContainer;
        private readonly HtmlDiv bodyContainer;

        private bool? collapseInitial;

        /// <summary>
        /// 
        /// </summary>
        public HtmlFieldset()
            : base( HtmlTag.Fieldset )
        {
            Controls.Add(legendContainer = new Control());
            Controls.Add(bodyContainer = new HtmlDiv());
        }

        /// <summary>
        /// 
        /// </summary>
        [Children]
        public ControlCollection Legend
        {
            get { return legendContainer.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Children(IsDefault = true)]
        public ControlCollection Body
        {
            get { return bodyContainer.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CssName BodyCssName
        {
            get => bodyContainer.CssName;
            set => bodyContainer.CssName = value;
        }

        /// <summary>
        /// 折叠启用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool CollapseEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 折叠初始状态
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression))]
        public Expression CollapseInitial
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void SetCollapseInitial(bool value)
        {
            CollapseInitial = value ? TrueExpression.Instance : FalseExpression.Instance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal bool GetCollapseInitial()
        {
            if (!CollapseEnable || Expression.IsNullOrEmpty(CollapseInitial) || IsDesigningControl)
            {
                return false;
            }

            return collapseInitial ??= CollapseInitial.Evaluate<bool>(RunningContext, CreateExpressionContext());
        }

        #region Legend内的标题区

        /// <summary>
        /// 
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public HtmlFieldset AddTitle(string title)
        {
            EnsureTitleContainer().Add(new HtmlText(title));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public HtmlFieldset AddTitle(Control control)
        {
            EnsureTitleContainer().Add(control);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ControlCollection EnsureTitleContainer()
        {
            HtmlFieldsetLegendTitle titleContainer = null;
            if (Legend.Count > 0)
            {
                foreach (Control control in Legend)
                {
                    if (control is HtmlFieldsetLegendTitle div)
                    {
                        titleContainer = div;
                        break;
                    }
                }
            }

            if (titleContainer == null)
            {
                Legend.Add(titleContainer = new HtmlFieldsetLegendTitle());
            }
            return titleContainer.Controls;
        }

        #endregion

        #region Legend内的子标题区

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subtitle"></param>
        /// <returns></returns>
        public HtmlFieldset AddSubtitle(string subtitle)
        {
            EnsureSubtitleContainer().Add(new HtmlText(subtitle));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public HtmlFieldset AddSubtitle(Control control)
        {
            EnsureSubtitleContainer().Add(control);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ControlCollection EnsureSubtitleContainer()
        {
            HtmlDiv subtitleContainer = null;
            if (Legend.Count > 0)
            {
                foreach (Control control in Legend)
                {
                    if (control is HtmlDiv div && div.CssName.Contains("subtitle"))
                    {
                        subtitleContainer = div;
                        break;
                    }
                }
            }

            if (subtitleContainer == null)
            {
                Legend.Add((subtitleContainer = new HtmlDiv()).AddCss("subtitle"));
            }
            return subtitleContainer.Controls;
        }

        #endregion

        #region Legend内的工具栏区

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public HtmlFieldset AddToolbar(Control control)
        {
            EnsureToolbarContainer().Add(control);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ControlCollection EnsureToolbarContainer()
        {
            HtmlDiv toolbarContainer = null;
            if (Legend.Count > 0)
            {
                foreach (Control control in Legend)
                {
                    if (control is HtmlDiv div && div.CssName.Contains(CSS_TOOLBAR))
                    {
                        toolbarContainer = div;
                        break;
                    }
                }
            }

            if (toolbarContainer == null)
            {
                Legend.Add((toolbarContainer = new HtmlDiv().SetDesignTitle("工具栏").As<HtmlDiv>()).AddCss(CSS_TOOLBAR));
            }
            return toolbarContainer.Controls;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public HtmlFieldset AddLegend(Control control)
        {
            Legend.Add(control);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public HtmlFieldset AddBody(Control control)
        {
            Body.Add(control);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal string GetBodyClientId()
        {
            return JoinClientId(ClientId, "body");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // Legend
            writer.RenderBeginTag(HtmlTag.Legend);
            foreach(Control legendChild in Legend)
            {
                legendChild.RenderControl(writer);
            }
            writer.RenderEndTag();

            // Body
            List<string> bodyCssList = new List<string>() { "fieldset-body" };
            foreach (var item in BodyCssName.ToPlainItems())
            {
                string itemCssName = item.Execute(RunningContext, bodyContainer);
                bodyCssList.Add(itemCssName);
            }
            if (CollapseEnable)
            {
                bodyCssList.Add("collapse");
                if (!GetCollapseInitial())
                {
                    bodyCssList.Add("show");
                }
                writer.AddAttribute(HtmlAttribute.Id, GetBodyClientId());
            }
            writer.AddAttribute(HtmlAttribute.Class, CUtil.Join(bodyCssList, " "));
            writer.RenderBeginTag(HtmlTag.Div);
            foreach(Control bodyChild in Body)
            {
                bodyChild.RenderControl(writer);
            }
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(FieldsetCssName.Normal);
            EnsureTitleContainer();
            EnsureToolbarContainer();
        }
    }
}
