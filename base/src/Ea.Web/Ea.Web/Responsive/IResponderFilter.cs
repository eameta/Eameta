using System;
using System.Collections.Generic;
using System.Text;
using Ea.Web.UI;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IResponderFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        bool Filter(Kernel kernel, ResponderMold mold);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        bool Filter(IRunningContext runningContext, Control control, Responder responder);
    }
}
