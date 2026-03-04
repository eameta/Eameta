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
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Text, ArgCount = 2)]
    public sealed class JsonContainsExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "JsonContains";

        /// <summary>
        /// 
        /// </summary>
        public JsonContainsExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="path"></param>
        public JsonContainsExpression(Expression jsonObject, Expression path) : base(jsonObject, path)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression JsonObject
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression JsonPath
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
            return new JsonContainsExpression();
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
            JsonObject jsonObject = JsonObject.EvaluateInternal<JsonObject>(runningContext, expressionContext);
            string jsonPath = JsonPath.EvaluateInternal<string>(runningContext, expressionContext);
            return JsonUtil.Contains(jsonObject, jsonPath);
        }
    }
}
