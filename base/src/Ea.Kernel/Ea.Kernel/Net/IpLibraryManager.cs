using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// IP库管理器
    /// </summary>
    sealed class IpLibraryManager
    {
        private readonly IIpLibrary first;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private IpLibraryManager(Kernel kernel)
        {
            foreach(IIpLibrary library in kernel.Extension.CreateInstances<IIpLibrary>())
            {
                first = library;
                break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public string GetPlace(IPAddress ipAddress)
        {
            if (IPAddress.IsLoopback(ipAddress))
            {
                return "本机";
            }

            if (ipAddress.IsIPv4MappedToIPv6)
            {
                ipAddress = ipAddress.MapToIPv4();
            }
            return first == null ? null : first.GetPlace(ipAddress);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static IpLibraryManager GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<IpLibraryManager>(() => new IpLibraryManager(kernel));
        }
    }
}
