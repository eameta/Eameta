using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public static class DataExpression
    {
        /// <summary>
        /// 
        /// </summary>
        internal static readonly TypedValue[] EmptyTypedValues = new TypedValue[0];

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static bool CheckAggregation(Expression expression)
        {
            if (expression == null)
            {
                return false;
            }

            foreach (Expression iterator in expression)
            {
                if (iterator is IAggregationExpression)
                {
                    return true;
                }
            }
            return false;
        }
    }
}