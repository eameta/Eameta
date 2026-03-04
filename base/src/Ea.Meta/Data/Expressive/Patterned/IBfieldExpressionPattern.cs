using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldExpressionPattern: IExpressionPattern
    {
        /// <summary>
        /// 尝试用给定业务元素来匹配当前模式。匹配时返回真值，并创建表达式样板；否则返回假。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, Bfield bfield, out Expression template);
    }
}
