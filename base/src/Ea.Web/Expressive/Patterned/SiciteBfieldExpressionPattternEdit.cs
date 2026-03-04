using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Extensive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(SiciteBfieldExpressionPattern))]
    sealed class SiciteBfieldExpressionPattternEdit : AbstractSiciteBfieldExpressionPattternEdit<AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractSiciteBfieldExpressionShortcutSelect<AbstractSiciteBfield> CreateShortcutSelect()
        {
            return new SiciteBfieldExpressionShortcutSelect();
        }
    }
}
