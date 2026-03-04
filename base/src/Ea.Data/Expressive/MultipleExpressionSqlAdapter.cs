using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// Arithmetic
    /// </summary>
    [ExpressionSqlAdapter( typeof(MultipleExpression) )]
    sealed class MultipleExpressionSqlAdapter: AbstractArithmeticExpressionSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string Operator => "*";
    }
}
