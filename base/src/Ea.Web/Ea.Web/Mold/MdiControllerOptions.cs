using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("09d77403-8a69-4bc0-8faa-a852776c34b3")] //0374d709698ac04b8faaa852776c34b3
    public sealed class MdiControllerOptions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        public MdiControllerOptions(string center)
        {
            Center = center;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Center
        {
            get;
        }
    }
}
