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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Net;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Input)]
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [GuidAttribute("32349803-30ee-469c-98c0-c0ed32b355f6")] //03983432ee309c4698c0c0ed32b355f6
    public sealed class TableClientFilterInput : AbstractHtmlInputValue<string>
    {
        private Control forControl;

        /// <summary>
        /// 绑定的目标控件DesignId
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(IDesignIdControl))]
        public Comb For
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Control ForControl
        {
            get { return forControl; }
            set
            {
                forControl = value;
                AbstractHtmlElementControl element = forControl as AbstractHtmlElementControl;
                if (element != null)
                {
                    element.IsShowClientId = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Inline
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            
            if (PlaceHolder == null)
            {
                PlaceHolder = "本页筛选";
            }

            if (ForControl == null)
            {
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".tableFilter();"));
            }
            else
            {
                JavascriptBuilder builder = new JavascriptBuilder().JQuery(this)
                    .Append(".tableFilter(")
                    .Append(new JsonObject().AddValue("table", ForControl.ClientId))
                    .Append(");");
                Script.RegisterAfterJs(builder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (Inline)
            {
                writer.AddAttribute(HtmlAttribute.Class, "input-group d-inline-flex w-auto");
            }
            else
            {
                writer.AddAttribute(HtmlAttribute.Class, "input-group");
            }
            writer.RenderBeginTag(HtmlTag.Div);
            
            base.Render(writer);

            // text
            writer.AddAttribute(HtmlAttribute.Class, "input-group-text");
            writer.AddStyleAttribute(HtmlStyle.Display, HtmlStyleValue.NONE);
            writer.RenderBeginTag(HtmlTag.Span);
            HttpUtil.HtmlEncode("", writer);
            writer.RenderEndTag();

            // 上一个
            writer.AddAttribute(HtmlAttribute.Class, "btn btn-secondary");
            writer.AddStyleAttribute(HtmlStyle.Display, HtmlStyleValue.NONE);
            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            writer.RenderBeginTag(HtmlTag.Button);
            HttpUtil.HtmlEncode("<", writer);
            writer.RenderEndTag();

            // 下一个
            writer.AddAttribute(HtmlAttribute.Class, "btn btn-secondary");
            writer.AddStyleAttribute(HtmlStyle.Display, HtmlStyleValue.NONE);
            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            writer.RenderBeginTag(HtmlTag.Button);
            HttpUtil.HtmlEncode(">", writer);
            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static TableClientFilterInput CreateInline()
        {
            return new TableClientFilterInput() { Inline = true }
                .As<TableClientFilterInput>();
        }
    }
}
