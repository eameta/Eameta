using Ea.Expressive;
using Ea.Operational;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 检查权限点权限
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Purview, ArgCount = 1)]
    public sealed class CheckPurviewPointExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "CheckPurviewPoint";

        /// <summary>
        /// 
        /// </summary>
        public CheckPurviewPointExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purviewPointId"></param>
        public CheckPurviewPointExpression(Expression purviewPointId) : base(purviewPointId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression PurviewPointId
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
            return new CheckPurviewPointExpression();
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
            Comb purviewPointId = PurviewPointId.Evaluate<Comb>(runningContext, expressionContext);
            UserRight userRight = UserRight.Get(runningContext, Principal.Current);
            return userRight.Check(purviewPointId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new CheckPurviewPointExpressionDisplayText(this));
        }
    }
}


