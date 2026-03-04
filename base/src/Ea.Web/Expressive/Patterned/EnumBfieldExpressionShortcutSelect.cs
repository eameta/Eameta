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
    sealed class EnumBfieldExpressionShortcutSelect : AbstractFieldBfieldExpressionShortcutSelect<EnumBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);

            foreach(object value in EnumUtil.GetValuesOrSingleValues(Bfield.EnumType))
            {
                expressions.Add(new UsualExpression(GetString(value) ?? value.ToString(), ValueExpression.Create((int)value)));
            }
        }
    }
}
