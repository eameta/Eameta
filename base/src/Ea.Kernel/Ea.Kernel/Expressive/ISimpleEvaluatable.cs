using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 简单估值接口，用于不依赖于运行上下文的情况，比如按条件查找插件
    /// </summary>
    public interface ISimpleEvaluatable
    {
        /// <summary>
        /// 执行估值
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        object Evaluate(ExpressionContext expressionContext, Type resultType);
    }
}
