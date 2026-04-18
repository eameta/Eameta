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

using Ea.Globalization;
using Ea.Xml;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 命名隐藏输入框，用于存储外部请求提交的值，以便在回发后继续使用
    /// </summary>
    public sealed class NamedInputHidden : AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public NamedInputHidden() : base(HtmlTag.Input)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public NamedInputHidden(string name) : base(HtmlTag.Input)
        {
            Name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public string InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetCurrentValue()
        {
            if (IsPostBack)
            {
                string value;
                if (Form.TryGetString(Name ?? UniqueId, out value))
                {
                    return value;
                }
                else
                {
                    return InitialValue;
                }
            }
            else
            {
                return InitialValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);
            attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.HIDDEN);
            attributes.Add(HtmlAttribute.Name, Name ?? UniqueId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            string valueString;
            if (IsPostBack)
            {
                if (!Form.TryGetString(Name ?? UniqueId, out valueString))
                {
                    valueString = InitialValue;
                }
            }
            else
            {
                valueString = InitialValue;
            }

            if (!string.IsNullOrEmpty(valueString))
            {
                Attributes.Add(HtmlAttribute.Value, valueString);
            }

            base.Render(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out string value)
        {
            return Form.TryGetString(Name ?? UniqueId, out value);
        }
    }
}