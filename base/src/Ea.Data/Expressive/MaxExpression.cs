using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Converge, ArgCount = 1)]
    public sealed class MaxExpression: FunctionExpression, IAggregationExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Max";

        /// <summary>
        /// 
        /// </summary>
        public MaxExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public MaxExpression( Expression argument )
            : base( argument )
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
        public Expression Argument
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new MaxExpression();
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataType"></param>
        /// <param name="expressionContexts"></param>
        /// <returns></returns>
        object IAggregationExpression.Aggregate(IRunningContext runningContext, DataType dataType, IEnumerable<ExpressionContext> expressionContexts)
        {
            IComparable max = (IComparable)dataType.EmptyValue;
            foreach (ExpressionContext expressionContext in expressionContexts)
            {
                object value = Argument.Evaluate(runningContext, expressionContext, dataType.NetType);
                if (max.CompareTo(value) < 0)
                {
                    max = (IComparable)value;
                }
            }
            return max;
        }
    }
}
