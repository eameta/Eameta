using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 响应者提供器接口
    /// </summary>
    public interface IResponderProvider
    {
        /// <summary>
        /// 是否符合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ResponderMold mold);

        /// <summary>
        /// 是否符合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, Responder responder, string arg);
    }
}
