using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPresenceKeyFactory
    {
        /// <summary>
        /// 
        /// </summary>
        string Root { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="pathSegments"></param>
        /// <returns></returns>
        PresenceKey Create(Kernel kernel, string[] pathSegments);
    }
}
