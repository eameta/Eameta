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
    [Product(typeof(BiciteBfieldExpressionPattern))]
    sealed class BiciteBfieldExpressionPattternEdit : AbstractBiciteBfieldExpressionPattternEdit<AbstractBiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override AbstractBiciteBfieldExpressionShortcutSelect<AbstractBiciteBfield> CreateShortcutSelect()
        {
            return new BiciteBfieldExpressionShortcutSelect();
        }
    }
}
