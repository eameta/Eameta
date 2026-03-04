using Ea.Web.UI.Designable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    public interface IQueryItemControl : IRequiredControlInterface
    {
        /// <summary>
        /// 
        /// </summary>
        Comb QueryItemId
        {
            get;
            set;
        }
    }
}
