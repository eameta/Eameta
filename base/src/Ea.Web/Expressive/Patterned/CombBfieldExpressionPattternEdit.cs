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
    [Product(typeof(CombBfieldExpressionPattern))]
    sealed class CombBfieldExpressionPattternEdit : AbstractFieldBfieldExpressionPattternEdit<AbstractCombBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractFieldBfieldExpressionShortcutSelect<AbstractCombBfield> CreateShortcutSelect()
        {
            return new CombBfieldExpressionShortcutSelect();
        }
    }
}
