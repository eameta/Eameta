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
    sealed class BooleanBfieldExpressionShortcutSelect : AbstractFieldBfieldExpressionShortcutSelect<BooleanBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);
            expressions.Add(new UsualExpression(GetString(UsualText.True), TrueExpression.Instance));
            expressions.Add(new UsualExpression(GetString(UsualText.False), FalseExpression.Instance));
        }
    }
}
