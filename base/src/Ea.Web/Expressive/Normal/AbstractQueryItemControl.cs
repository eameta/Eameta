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

using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Net;
using Ea.Web.Data.Field;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Div)]
    public abstract class AbstractQueryItemControl: AbstractHtmlElementControl
    {
        private readonly Control labelContainer;
        private readonly Control bodyContainer;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractQueryItemControl()
            : base(HtmlTag.Div)
        {
            Controls.Add(labelContainer = new Control());
            Controls.Add(bodyContainer = new Control());
            AddCss(QueryCssName.QueryItem);
        }

        /// <summary>
        /// 标签区
        /// </summary>
        [Children]
        public virtual ControlCollection Label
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
        /// 标签隐藏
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
        [XmlIgnore]
        public virtual ControlCollection Body
        {
            get { return bodyContainer.Controls; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Inline
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // 标签
            if (!LabelIsHidden)
            {
                writer.AddAttribute(HtmlAttribute.Class, "query-label");

                string labelText = null;
                if (LabelText != null)
                {
                    labelText = LabelText.Get(RunningContext);
                    RenderLabelTextBeforeTag(writer, labelText);
                }
                else
                {
                    BeforeRenderLabel(writer);
                }
                writer.RenderBeginTag(HtmlTag.Label);
                try
                {
                    if (labelText != null)
                    {
                        HttpUtil.HtmlEncode(labelText, writer);
                    }
                    else if (Label.Count > 0)
                    {
                        foreach (Control control in Label)
                        {
                            control.RenderControl(writer);
                        }
                    }
                    else
                    {
                        RenderLabel(writer);
                    }
                }
                catch (Exception ex)
                {
                    Register(writer, ex);
                }
                writer.RenderEndTag();
            }

            // 呈现内容
            writer.AddAttribute(HtmlAttribute.Class, "query-body");
            writer.RenderBeginTag(HtmlTag.Div);
            foreach (Control control in Body)
            {
                control.RenderControl(writer);
            }
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="labelText"></param>
        protected virtual void RenderLabelTextBeforeTag(HtmlWriter writer, string labelText)
        {
            writer.AddAttribute(HtmlAttribute.Title, labelText);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void BeforeRenderLabel(HtmlWriter writer)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected virtual void RenderLabel(HtmlWriter writer)
        {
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
            if (this is QueryItemControl queryItemControl)
            {
                try
                {
                    return runningContext.Service<IBentityQueryService>().GetItem(queryItemControl.QueryItemId).GetDesigningDisplayName(runningContext);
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

            // 子控件
            foreach (Control child in Controls)
            {
                RetrieveFriendlyName(runningContext, builder, child);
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
    }
}
