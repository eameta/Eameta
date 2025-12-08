using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Data, ArgCount = 1)]
    public sealed class GetFullTokenExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetFullToken";

        /// <summary>
        /// 
        /// </summary>
        public GetFullTokenExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        public GetFullTokenExpression(Expression dataKey)
            : base(dataKey)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DataKey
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
            return new GetFullTokenExpression();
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
            DataKey dataKey = DataKey.Evaluate<DataKey>(runningContext, expressionContext);
            return $"[{runningContext.Service<IBentityService>().Get(dataKey.EntitySn).DisplayName.Get(runningContext)}]{Inquiry.GetToken(runningContext, dataKey)}";
        }
    }
}

