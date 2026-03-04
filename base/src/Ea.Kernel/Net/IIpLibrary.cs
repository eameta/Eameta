using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Net
{
    /// <summary>
    /// IP库接口，用于查询IP地址对应的地理位置
    /// </summary>
    public interface IIpLibrary
    {
        /// <summary>
        /// 查询IP地址对应的地理位置
        /// </summary>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        string GetPlace(IPAddress ipAddress);
    }
}
