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
using System.Text;
using Ea.Json;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JavascriptBuilder
    {
        private readonly HashSet<string> requires = new HashSet<string>();
        private readonly StringBuilder builder = new StringBuilder();

        /// <summary>
        /// 
        /// </summary>
        public JavascriptBuilder()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        public JavascriptBuilder(string statement)
        {
            builder.Append(statement);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder Clear()
        {
            requires.Clear();
            builder.Length = 0;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        public JavascriptBuilder Comment(string comment)
        {
            ArgumentValidation.CheckNull(nameof(comment), comment);
            return CommentImpl(comment, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        public JavascriptBuilder Comment(Exception exception)
        {
            ArgumentValidation.CheckNull(nameof(exception), exception);
            return CommentImpl(EaException.MessageAndStack(exception), false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        private JavascriptBuilder CommentImpl(string comment, bool inline)
        {
            if (inline)
            {
                builder.Append("/* ").Append(comment).Append(" */");
            }
            else
            {
                builder.AppendLine().AppendLine("/*").AppendLine(comment).AppendLine("*/");
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public JavascriptBuilder JQuery(AbstractHtmlElementControl control)
        {
            ArgumentValidation.CheckNull(nameof(control), control);
            control.IsShowClientId = true;
            builder.Append("$('#").Append(control.ClientId).Append("')");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public JavascriptBuilder JQuery(string clientId)
        {
            ArgumentValidation.CheckEmpty(nameof(clientId), clientId);
            builder.Append("$('#").Append(clientId).Append("')");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public JavascriptBuilder VarEq(string variableName)
        {
            ArgumentValidation.CheckEmpty("variableName", variableName);
            builder.Append("var ").Append(variableName).Append("=");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <returns></returns>
        public JavascriptBuilder Append(string statement)
        {
            builder.Append(statement);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public JavascriptBuilder Append(JsonObject jsonObject)
        {
            builder.Append(jsonObject.ToString());
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder Dot()
        {
            builder.Append(Formatter.DOT);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder LeftBracket()
        {
            builder.Append(Formatter.LEFT_BRACKET);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder RightBracket()
        {
            builder.Append(Formatter.RIGHT_BRACKET);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder RightBracketSemicolon()
        {
            builder.Append(Formatter.RIGHT_BRACKET).Append(";");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder Comma()
        {
            builder.Append(Formatter.COMMA);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="statement"></param>
        /// <returns></returns>
        public JavascriptBuilder Comma(string statement)
        {
            builder.Append(Formatter.COMMA).Append(statement);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public JavascriptBuilder Comma(JsonObject jsonObject)
        {
            builder.Append(Formatter.COMMA)
                .Append(jsonObject == null ? JsUtil.NULL : jsonObject.ToString());
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder Semicolon()
        {
            builder.Append(";");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public JavascriptBuilder JQuery(Control control)
        {
            ArgumentValidation.CheckNull("control", control);
            builder.Append("$(");
            InnerAppendString("#" + control.ClientId);
            builder.Append(")");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder ArrayGet(string value)
        {
            builder.Append("[");
            InnerAppendString(value);
            builder.Append("]");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder String(string value)
        {
            InnerAppendString(value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder CommaString(string value)
        {
            builder.Append(Formatter.COMMA);
            InnerAppendString(value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder CommaString(Kernel kernel, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            builder.Append(Formatter.COMMA);
            if (value == null)
            {
                builder.Append(JsUtil.NULL);
            }
            else
            {
                string serialized = kernel.Plain.Serialize(value);
                InnerAppendString(serialized);
                return this;
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder CommaInt32(int value)
        {
            builder.Append(Formatter.COMMA)
                .Append(Plain.Serialize(value));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder CommaBoolean(bool value)
        {
            builder.Append(Formatter.COMMA)
                .Append(JsUtil.ToJs(value));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder Int32(int value)
        {
            builder.Append(Plain.Serialize(value));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JavascriptBuilder Comb(Comb value)
        {
            InnerAppendString(Plain.Serialize(value));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder Line()
        {
            builder.AppendLine();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder GetOpener()
        {
            builder.Append("Ea.getOpener()");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JavascriptBuilder CloseModal()
        {
            builder.Append("Ea.closeModal()");
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void InnerAppendString(string value)
        {
            if (value == null)
            {
                builder.Append(JsUtil.NULL);
            }
            else if (value.Length == 0)
            {
                builder.Append("''");
            }
            else
            {
                builder.Append("'")
                    .Append(JsUtil.Escape(value))
                    .Append("'");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder merged;
            if (requires.Count > 0)
            {
                merged = new StringBuilder("(")
                    .Append("function(){")
                    .Append(builder)
                    .Append("})();");
            }
            else
            {
                merged = new StringBuilder().Append(builder);
            }

            return merged.ToString();
        }
    }
}
