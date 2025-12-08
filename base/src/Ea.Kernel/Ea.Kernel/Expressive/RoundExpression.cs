using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, Category = FunctionCategory.Numeric, ArgCount = 3)]
    public sealed class RoundExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Round";

        /// <summary>
        /// 
        /// </summary>
        public RoundExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        /// <param name="decimals"></param>
        /// <param name="midpointRounding"></param>
        public RoundExpression(Expression argument, Expression decimals, Expression midpointRounding) : base(argument, decimals, midpointRounding)
        {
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
        public Expression Decimals
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression MidpointRounding
        {
            get { return Children[2]; }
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
            return new RoundExpression();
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
            decimal argument = Argument.EvaluateInternal<decimal>(runningContext, expressionContext);
            int decimals = Decimals.EvaluateInternal<int>(runningContext, expressionContext);
            MidpointRounding midpointRounding = Plain.DeserializeEnum<MidpointRounding>(MidpointRounding.EvaluateInternal<string>(runningContext, expressionContext));
            return Math.Round(argument, decimals, midpointRounding);
        }
    }
}
