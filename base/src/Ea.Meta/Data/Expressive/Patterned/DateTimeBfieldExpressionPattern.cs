
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DateTimeBfieldExpressionPattern : AbstractDateTimeBfieldExpressionPattern<AbstractDateTimeBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        protected override bool IsMatchRight(IRunningContext runningContext, ExpressionResource resource, Expression right)
        {
            return !(right is DateAddExpression);
        }
    }
}
