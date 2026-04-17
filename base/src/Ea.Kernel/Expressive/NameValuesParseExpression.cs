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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(object), Category = FunctionCategory.Text, ArgCount = 3)]
    public sealed class NameValuesParseExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "NameValuesParse";

        /// <summary>
        /// 
        /// </summary>
        public NameValuesParseExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="nameValueSeparator"></param>
        /// <param name="groupSeparator"></param>
        public NameValuesParseExpression(Expression text, Expression nameValueSeparator, Expression groupSeparator) : base(text, nameValueSeparator, groupSeparator)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Text
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression NameValueSeparator
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression GroupSeparator
        {
            get { return Children[2]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new NameValuesParseExpression();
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
            string text = Text.EvaluateInternal<string>(runningContext, expressionContext);
            string nameValueSeparator = NameValueSeparator.EvaluateInternal<string>(runningContext, expressionContext);
            string groupSeparator = GroupSeparator.EvaluateInternal<string>(runningContext, expressionContext);

            string[] pairs;
            if (string.IsNullOrEmpty(groupSeparator))
            {
                pairs = new string[] { text };
            }
            else
            {
                pairs = text.Split(groupSeparator);
            }

            NameValueCollection nameValues = new NameValueCollection();
            foreach (string nameValuePair in pairs)
            {
                int pos = nameValuePair.IndexOf(nameValueSeparator);
                if (pos >= 0)
                {
                    string name = nameValuePair.Substring(0, pos);
                    string value = nameValuePair.Substring(pos + nameValueSeparator.Length);
                    nameValues.Add(name, value);
                }
                else
                {
                    nameValues.Add(nameValuePair, string.Empty);
                }
            }

            return nameValues;
        }
    }
}
