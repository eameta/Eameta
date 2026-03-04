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
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.Data, ArgCount = 1)]
    public class GetEntitySnExpression: FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetEntitySn";

        /// <summary>
        /// 
        /// </summary>
        public GetEntitySnExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public GetEntitySnExpression(Expression entityName)
            : base(entityName)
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
            return new GetEntitySnExpression();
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
            return runningContext.Service<IEntityService>().Get(entityName).Sn;
        }
    }
}
