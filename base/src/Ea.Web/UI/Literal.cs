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
using Ea.Globalization;
using Ea.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 静态HTML控件，不支持绑定值（提供本控件是为了提高性能）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Text))]
    [GuidAttribute("b7d77403-a603-4df9-be26-cccb1b069b34")] //0374d7b703a6f94dbe26cccb1b069b34
    public sealed class Literal: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public const string EMSP = "&emsp;";
        /// <summary>
        /// 
        /// </summary>
        public const string NBSP = "&nbsp;";

        /// <summary>
        /// 静态纯文本控件，不支持绑定值（提供本控件是为了提高性能）
        /// </summary>
        public Literal()
        {
        }

        /// <summary>
        /// 静态纯文本控件，不支持绑定值（提供本控件是为了提高性能）
        /// </summary>
        /// <param name="value"></param>
        public Literal( string value )
        {
            Value = value;
        }


        /// <summary>
        /// 静态纯文本控件，不支持绑定值（提供本控件是为了提高性能）
        /// </summary>
        /// <param name="value"></param>
        public Literal(object value)
        {
            if (value != null)
            {
                Value = value.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public AbstractText Value
        {
            get;
            set;
        }

        /// <summary>
        /// 动态估值
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsDynamic
        {
            get;
            set;
        }

        /// <summary>
        /// 设计时文本（设计时友好显示）
        /// </summary>
        [XmlIgnoreValue("")]
        public string DesigningValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render( HtmlWriter writer )
        {
            string valueString = Value?.Get(RunningContext);

            if (IsDesignable)
            {
                // 这里采用了生僻的bdo标签，是为了避免对已有样式造成破坏
                writer.AddAttribute(HtmlAttribute.Id, ClientId);
                writer.RenderBeginTag(HtmlTag.Bdo);
                if (!string.IsNullOrEmpty(DesigningValue))
                {
                    writer.Write(DesigningValue);
                }
                else
                {
                    writer.Write(valueString ?? Formatter.SPACE);
                }
                writer.RenderEndTag();
                return;
            }

            if (!string.IsNullOrEmpty(valueString))
            {
                if (!IsDesignable && IsDynamic)
                {
                    valueString = new DynamicText(valueString).Evaluate(RunningContext, CreateExpressionContext());
                }
                writer.Write(valueString);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Literal Space()
        {
            return new Literal(Formatter.SPACE);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public static Literal Nbsp(int count)
        {
            return new Literal(Formatter.Repeat("&nbsp;", count));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public static Literal Emsp(int count)
        {
            return new Literal(Formatter.Repeat(EMSP, count));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Literal CrLf()
        {
            return new Literal(Environment.NewLine);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Literal OpenParen()
        {
            return new Literal("(");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Literal CloseParen()
        {
            return new Literal(")");
        }
    }
}
