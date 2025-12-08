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
    [Product(typeof(Int32BfieldExpressionPattern))]
    sealed class Int32BfieldExpressionPattternEdit : AbstractInt32BfieldExpressionPattternEdit<AbstractInt32Bfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractFieldBfieldExpressionShortcutSelect<AbstractInt32Bfield> CreateShortcutSelect()
        {
            return new Int32BfieldExpressionShortcutSelect();
        }
    }
}
