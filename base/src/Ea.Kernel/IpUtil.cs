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

using Ea.Net;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class IpUtil
    {
        /// <summary>
        /// IP地址的最大长度（文本长度），不带前缀说明为39位
        /// </summary>
        /// <remarks>
        /// CDCD:910A:2222:5498:8475:1111:3900:2020
        /// CDCD:910A:2222:5498:8475:1111:3900:2020/104
        /// </remarks>
        public const int MAX_LENGTH = 43;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty(IPAddress address)
        {
            return address == null || address == IPAddress.None || address == IPAddress.IPv6None;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public static string ToHex(IPAddress address)
        {
            ArgumentValidation.CheckNull(nameof(address), address);

            StringBuilder builder = new StringBuilder();
            if (address.AddressFamily == AddressFamily.InterNetwork)
            {
                // IPv4格式时，前导零补齐
                builder.Append('0', 24);
            }

            foreach (Byte _byte in address.GetAddressBytes())
            {
                builder.Append(_byte.ToString("X2"));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 转换为16进制分组形式
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public static string ToHexGroups(IPAddress address)
        {
            ArgumentValidation.CheckNull(nameof(address), address);

            StringBuilder builder = new StringBuilder();
            if (address.AddressFamily == AddressFamily.InterNetwork)
            {
                // IPv4格式时，前导零补齐
                builder.Append("0000:0000:0000:0000:0000:0000:");
            }

            byte[] bytes = address.GetAddressBytes();
            for (int i = 0; i < bytes.Length; i = i + 2)
            {
                if (i != 0)
                {
                    builder.Append(":");
                }
                builder.Append(bytes[i].ToString("X2")).Append(bytes[i + 1].ToString("X2"));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maskAddress"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        public static IPAddress Mask(IPAddress maskAddress, IPAddress address)
        {
            ArgumentValidation.CheckNull(nameof(maskAddress), maskAddress);
            ArgumentValidation.CheckNull(nameof(address), address);

            byte[] maskAddressBytes = maskAddress.GetAddressBytes();
            byte[] addressBytes = address.GetAddressBytes();
            byte[] results = new byte[addressBytes.Length];

            int length = maskAddressBytes.Length;
            for (int i = 0; i < length; i = i + 2)
            {
                UInt16 mask = BitConverter.ToUInt16(maskAddressBytes, i);
                UInt16 current = BitConverter.ToUInt16(addressBytes, i);
                byte[] bytes = BitConverter.GetBytes(mask & current);
                results[i] = bytes[0];
                results[i + 1] = bytes[1];
            }

            return new IPAddress(results);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <param name="beginAddress">起始IP</param>
        /// <param name="endAddress">结束IP（可以为空）</param>
        /// <returns></returns>
        public static bool Include(IPAddress address, IPAddress beginAddress, IPAddress endAddress)
        {
            ArgumentValidation.CheckNull(nameof(address), address);
            ArgumentValidation.CheckNull(nameof(beginAddress), beginAddress);

            string addressHex = ToHex(address);
            string beginHex = ToHex(beginAddress);
            if (endAddress == null)
            {
                return beginHex == addressHex;
            }

            string endHex = ToHex(endAddress);

            return beginHex == addressHex || endHex == addressHex
                     || (String.Compare(addressHex, beginHex, true, CultureInfo.InvariantCulture) > 0 && String.Compare(addressHex, endHex, true, CultureInfo.InvariantCulture) < 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        public static string GetPlace(Kernel kernel, IPAddress address)
        {
            ArgumentValidation.CheckNull(nameof(address), address);
            return IpLibraryManager.GetInstance(kernel).GetPlace(address);
        }
    }
}
