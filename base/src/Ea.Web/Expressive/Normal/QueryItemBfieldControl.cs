using Ea.Data.Expressive.Normal;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class QueryItemBfieldControl: QueryItemControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected QueryItemBfield QueryItemBfield
        {
            get => (QueryItemBfield)QueryItem;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (DataContext.Contains<BentityRuntimeAccess>())
            {
                BentityRuntimeAccess bentityRuntimeAccess = DataContext.Get<BentityRuntimeAccess>();
                if (!bentityRuntimeAccess.EnsureGet(QueryItemBfield.BfieldName).IsReadable())
                {
                    Visible = false;
                }
            }
        }
    }
}
