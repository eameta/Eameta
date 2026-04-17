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
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class StringExpression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "String";

        /// <summary>
        /// 
        /// </summary>
        public static new StringExpression Empty = new StringExpression(string.Empty);

        private readonly string value;

        /// <summary>
        /// 
        /// </summary>
        public StringExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public StringExpression(string value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object ObjectValue => Value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append('"').Append(Escape(value)).Append('"');
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new StringExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new StringExpression(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            return value;
        }

        #region Escape和Unescape

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static string Escape(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            StringBuilder builder = new StringBuilder(text.Length);
            foreach (char chr in text)
            {
                switch (chr)
                {
                    case '"':
                        builder.Append("\"\"");
                        break;

                    case '\\':
                        builder.Append("\\\\");
                        break;

                    case '\b':
                        builder.Append("\\b");
                        break;

                    case '\t':
                        builder.Append("\\t");
                        break;

                    case '\n':
                        builder.Append("\\n");
                        break;

                    case '\f':
                        builder.Append("\\f");
                        break;

                    case '\r':
                        builder.Append("\\r");
                        break;

                    default:
                        builder.Append(chr);
                        break;
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string Unescape(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            StringBuilder builder = new StringBuilder(text.Length);
            bool escaping = false;
            foreach (char chr in text)
            {
                if (escaping)
                {
                    switch (chr)
                    {
                        case '"':
                            builder.Append('"');
                            break;

                        case '\\':
                            builder.Append('\\');
                            break;

                        case 'b':
                            builder.Append('\b');
                            break;

                        case 't':
                            builder.Append('\t');
                            break;

                        case 'n':
                            builder.Append('\n');
                            break;

                        case 'f':
                            builder.Append('\f');
                            break;

                        case 'r':
                            builder.Append('\r');
                            break;
                    }
                    escaping = false;
                }
                else if (chr == '\\')
                {
                    escaping = true;
                }
                else
                {
                    builder.Append(chr);
                }
            }

            return builder.ToString();
        }

        #endregion
    }
}