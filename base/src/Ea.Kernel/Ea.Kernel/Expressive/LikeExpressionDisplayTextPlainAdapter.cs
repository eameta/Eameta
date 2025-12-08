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
