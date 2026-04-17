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
    /// 
    /// </summary>
    sealed class LikeExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<LikeExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, LikeExpressionDisplayText displayText, StringBuilder writer)
        {
            Expression patternExpression = displayText.Value.Pattern;

            if (patternExpression is StringExpression stringExpression)
            {
                string pattern = stringExpression.Value;
                if (pattern.StartsWith('%'))
                {
                    if (pattern.EndsWith("%"))
                    {
                        // 包含
                        writer.Append("包含").Append(pattern.Trim('%'));
                    }
                    else
                    {
                        // 以**结尾
                        writer.AppendFormat("以{0}结尾", pattern.Trim('%'));
                    }
                }
                else
                {
                    if (pattern.EndsWith("%"))
                    {
                        // 以**开头
                        writer.AppendFormat("以{0}起始", pattern.Trim('%'));
                    }
                    else
                    {
                        // 匹配
                        writer.AppendFormat("匹配{0}", pattern);
                    }
                }
            }
            else
            {
                writer.Append("匹配");
                writer.Append(patternExpression.ToString());
            }
        }
    }
}
