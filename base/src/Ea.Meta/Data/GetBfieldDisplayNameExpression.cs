using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ea.Data
{
    /// <summary>
    /// 获取字段显示名
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.Other, ArgCount = 2)]
    public sealed class GetBfieldDisplayNameExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetBfieldDisplayName";

        /// <summary>
        /// 
        /// </summary>
        public GetBfieldDisplayNameExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        public GetBfieldDisplayNameExpression(Expression entityName, Expression bfieldName) : base(entityName, bfieldName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression EntityName
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression BfieldName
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
            return new GetBfieldDisplayNameExpression();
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
            string entityName = EntityName.Evaluate<string>(runningContext, expressionContext);
            string bfieldName = BfieldName.Evaluate<string>(runningContext, expressionContext);
            return runningContext.Service<IBentityService>().Get(entityName).Get(bfieldName).DisplayName.Get(runningContext);
        }
    }
}
