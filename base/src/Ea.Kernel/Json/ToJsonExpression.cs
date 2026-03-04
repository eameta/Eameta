using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(JsonObject), Category = FunctionCategory.Text, ArgCount = 1)]
    public sealed class ToJsonExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "ToJson";

        /// <summary>
        /// 
        /// </summary>
        public ToJsonExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonString"></param>
        public ToJsonExpression(Expression jsonString) : base(jsonString)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression JsonString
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
            return new ToJsonExpression();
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
            string jsonString = JsonString.EvaluateInternal<string>(runningContext, expressionContext);
            return JsonObject.Deserialize(jsonString);
        }
    }
}
