using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    class AddinAssemblyLoadContext: AssemblyLoadContext
    {
        /// <summary>
        /// 
        /// </summary>
        public AddinAssemblyLoadContext(): base(true)
        {
        }
    }
}
