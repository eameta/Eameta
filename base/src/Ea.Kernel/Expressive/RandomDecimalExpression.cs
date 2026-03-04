using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 获取随机数
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Numeric, ArgCount = 2)]
    public sealed class RandomDecimalExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "RandomDecimal";

        /// <summary>
        /// 
        /// </summary>
        public RandomDecimalExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="minValue"></param>
        /// <param name="maxValue"></param>
        public RandomDecimalExpression(Expression minValue, Expression maxValue) : base(minValue, maxValue)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression MinValue
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression MaxValue
        {
            get { return Children[1]; }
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
            return new RandomDecimalExpression();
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
            decimal min = MinValue.EvaluateInternal<decimal>(runningContext, expressionContext);
            decimal max = MaxValue.EvaluateInternal<decimal>(runningContext, expressionContext);
            decimal d = Convert.ToDecimal(new Random(Guid.NewGuid().GetHashCode()).NextDouble());
            return (max - min) * d + min;
        }
    }
}
