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
    [ExpressionSqlAdapter( typeof(SubtractExpression) )]
    sealed class SubtractExpressionSqlAdapter : AbstractArithmeticExpressionSqlAdapter
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string Operator => "-";
    }
}
