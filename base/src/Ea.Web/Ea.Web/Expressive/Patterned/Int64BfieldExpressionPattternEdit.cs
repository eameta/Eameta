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
    [Product(typeof(Int64BfieldExpressionPattern))]
    sealed class Int64BfieldExpressionPattternEdit : AbstractInt64BfieldExpressionPattternEdit<AbstractInt64Bfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractFieldBfieldExpressionShortcutSelect<AbstractInt64Bfield> CreateShortcutSelect()
        {
            return new Int64BfieldExpressionShortcutSelect();
        }
    }
}
