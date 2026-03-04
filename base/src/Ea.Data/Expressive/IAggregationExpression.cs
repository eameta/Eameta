using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Primitive;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 聚合表达式应实现的接口
    /// </summary>
    public interface IAggregationExpression
    {
        /// <summary>
        /// 聚合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataType"></param>
        /// <param name="expressionContexts"></param>
        /// <returns></returns>
        object Aggregate( IRunningContext runningContext, DataType dataType, IEnumerable<ExpressionContext> expressionContexts );
    }
}
