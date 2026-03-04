using Ea.Dxl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class RootEqls
    {
        /// <summary>
        /// 
        /// </summary>
        public DxlSampleEqlsConfig Page
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Eqls Eqls
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void SaveToRoot(IRunningContext runningContext)
        {
            Page.EqlsJson = JsonUtil.Serialize(runningContext.Kernel, true, Eqls).ToString();
        }
    }
}
