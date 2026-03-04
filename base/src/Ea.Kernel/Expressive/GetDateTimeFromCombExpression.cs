using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 提取Comb中的日期时间
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.DateTime, ArgCount = 1)]
    public sealed class GetDateTimeFromCombExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetDateTimeFromComb";

        /// <summary>
        /// 
        /// </summary>
        public GetDateTimeFromCombExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comb"></param>
        public GetDateTimeFromCombExpression(Expression comb) : base(comb)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Comb
        {
            get { return Children[0]; }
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
            return new GetDateTimeFromCombExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>s
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            Comb comb = Comb.EvaluateInternal<Comb>(runningContext, expressionContext);
            return comb.GetDateTime();
        }
    }
}
