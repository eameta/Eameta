using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IExpressionDisplayTextPlainAdapter
    {
        /// <summary>
        /// 显示文本类型
        /// </summary>
        Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        void Write(IRunningContext runningContext, ExpressionResource resource, ExpressionDisplayText displayText, StringBuilder writer);
    }
}
