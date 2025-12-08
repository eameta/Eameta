using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class RecordSumRelationalExpressionRightShortcutSelect : AbstractExpressionShortcutSelect
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);
            expressions.Add(new UsualExpression("0", new DecimalExpression(0m)));
            expressions.Add(new UsualExpression("1", new DecimalExpression(1m)));
        }
    }
}
