using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractIpLibrary : IIpLibrary
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        string IIpLibrary.GetPlace(IPAddress ipAddress)
        {
            if (ipAddress == null)
            {
                return null;
            }
            return GetPlace(ipAddress);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        protected abstract string GetPlace(IPAddress ipAddress);
    }
}
