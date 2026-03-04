using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof(AddExpression) )]
    sealed class AddExpressionSqlAdapter: AbstractArithmeticExpressionSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string Operator => "+";
    }
}
