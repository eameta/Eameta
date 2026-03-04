using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 总计数，仅用于分组报表（如：计算占比）
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Report, ArgCount = 0)]
    public sealed class CountAllExpression: FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "CountAll";

        /// <summary>
        /// 
        /// </summary>
        public CountAllExpression()
        {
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
            return new CountAllExpression();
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
            throw new NotSupportedException();
        }
    }
}
