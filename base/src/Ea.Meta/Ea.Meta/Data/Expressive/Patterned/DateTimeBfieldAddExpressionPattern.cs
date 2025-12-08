
using Ea.Expressive;
using Ea.Expressive.SystemParameters;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DateTimeBfieldAddExpressionPattern : AbstractDateTimeBfieldExpressionPattern<AbstractDateTimeBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>b
        /// <param name="right"></param>
        /// <returns></returns>
        protected override bool IsMatchRight(IRunningContext runningContext, ExpressionResource resource, Expression right)
        {
            return right is DateAddExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <returns></returns>
        protected override Expression CreateRight(IRunningContext runningContext, ExpressionResource resource)
        {
            return new DateAddExpression(new StringExpression("day"), new Int32Expression(1), ParameterExpression.CreateSystem<CurrentDateTimeParameter>());
        }
    }
}
