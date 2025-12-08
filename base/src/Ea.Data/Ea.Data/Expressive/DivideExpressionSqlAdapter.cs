using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof( DivideExpression ) )]
    sealed class DivideExpressionSqlAdapter: AbstractArithmeticExpressionSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string Operator => "/";
    }
}
