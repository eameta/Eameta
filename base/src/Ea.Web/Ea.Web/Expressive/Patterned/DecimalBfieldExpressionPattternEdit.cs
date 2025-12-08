using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Expressive;
using Ea.Extensive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(DecimalBfieldExpressionPattern))]
    sealed class DecimalBfieldExpressionPattternEdit : AbstractDecimalBfieldExpressionPattternEdit<AbstractDecimalBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractFieldBfieldExpressionShortcutSelect<AbstractDecimalBfield> CreateShortcutSelect()
        {
            return new DecimalBfieldExpressionShortcutSelect();
        }
    }
}
