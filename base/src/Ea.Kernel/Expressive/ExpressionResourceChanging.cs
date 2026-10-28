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

namespace Ea.Expressive
{
    /// <summary>
    /// 用于表达式转换的转换器
    /// </summary>
    public sealed class ExpressionResourceChanging
    {
        private readonly Dictionary<string, string> sourceChangings = new Dictionary<string, string>();

        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, string> SourceChangings
        {
            get { return sourceChangings; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public Expression Change(Expression expression)
        {
            // 处理变量
            VariableExpression variableExpression = expression as VariableExpression;
            if (variableExpression != null)
            {
                // 来源改名
                string newSourcePrefix;
                if (SourceChangings.TryGetValue(variableExpression.VariableName.SourcePrefix, out newSourcePrefix))
                {
                    return variableExpression.VariableName.ChangeSourcePrefix(newSourcePrefix).CreateVariable();
                }
            }

            return expression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oldSourcePrefix"></param>
        /// <param name="newSourcePrefix"></param>
        /// <returns></returns>
        public ExpressionResourceChanging AddSource(string oldSourcePrefix, string newSourcePrefix)
        {
            SourceChangings.Add(oldSourcePrefix, newSourcePrefix);
            return this;
        }
    }
}
