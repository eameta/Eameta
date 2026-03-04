using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CheckOperationExpressionPattern : AbstractSpecialExpressionPattern
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(CheckOperationExpression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression)
        {
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        protected override Expression CreateStandard(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            Operation first = CUtil.First(runningContext.Service<IOperationService>().Operations, false);
            return first == null ? null : new CheckOperationExpression(new CombExpression(first.Id));
        }
    }
}
