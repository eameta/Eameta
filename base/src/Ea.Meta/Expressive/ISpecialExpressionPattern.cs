using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 特殊表达式模式
    /// </summary>
    public interface ISpecialExpressionPattern: IExpressionPattern
    {
        /// <summary>
        /// 创建样板表达式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        Expression CreateStandard(IRunningContext runningContext, ExpressionResource expressionResource);
    }
}
