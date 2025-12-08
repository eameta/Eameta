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
    internal sealed class RootEmls
    {
        /// <summary>
        /// 
        /// </summary>
        public DxlSampleEmlsConfig Page
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Emls Emls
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
            Page.EmlsJson = JsonUtil.Serialize(runningContext.Kernel, true, Emls).ToString();
        }
    }
}
