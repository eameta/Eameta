using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 获取表显示名
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.Other, ArgCount = 1)]
    public sealed class GetBentityDisplayNameExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetBentityDisplayName";

        /// <summary>
        /// 
        /// </summary>
        public GetBentityDisplayNameExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameOrSn"></param>
        public GetBentityDisplayNameExpression(Expression nameOrSn) : base(nameOrSn)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression NameOrSn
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
            return new GetBentityDisplayNameExpression();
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
            object nameOrSn = NameOrSn.Evaluate(runningContext, expressionContext, typeof(object));
            if (nameOrSn is string name)
            {
                return runningContext.Service<IBentityService>().Get(name).DisplayName.Get(runningContext);
            }
            else
            {
                int sn = (int)nameOrSn;
                return runningContext.Service<IBentityService>().Get(sn).DisplayName.Get(runningContext);
            }
        }
    }
}
