// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
