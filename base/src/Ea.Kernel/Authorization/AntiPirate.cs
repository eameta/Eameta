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

using Org.BouncyCastle.Tls.Crypto.Impl;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 反盗版类
    /// </summary>
    /// <remarks>
    /// 本类存放正常的Lincense解析功能和授权检查。
    /// </remarks>
    public static class AntiPirate
    {
        private static ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 检查当前机器标识与目标机器标识是否一致
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public static bool Check(string target)
        {
            if (target == null)
            {
                return false;
            }


            try
            {
                string targetMacsString = Util.UnzipBase64Url(target);
                string[] targetMacs = targetMacsString.Split(Formatter.COMMA);
                IList<string> currentMacs = GetMacs();

                foreach (string currentMac in currentMacs)
                {
                    foreach (string targetMac in targetMacs)
                    {
                        if (string.Equals(targetMac, currentMac, StringComparison.InvariantCultureIgnoreCase))
                        {
                            return true;
                        }
                    }
                }

                Logger.Warn(string.Format(@"Check machine code mismatch.
Target Macs: {0}
Current Macs:{1}", targetMacsString, String.Join(",", currentMacs)));
                return false;
            }
            catch (FormatException ex)
            {
                Logger.Error(String.Format("Check machine code error, target: {0}.", target), ex);
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error(String.Format("Check machine code error, target: {0}.", target), ex);
                throw;
            }
        }

        /// <summary>
        /// 获取机器标识
        /// </summary>
        /// <returns></returns>
        public static string GetMachineCode()
        {
            string macs = GetMacsString();
            if (macs.Length == 0)
            {
                return string.Empty;
            }
            return Util.ZipBase64Url(macs);
        }

        #region 获取网卡地址

        /// <summary>
        /// 依次尝试三种方式获取网卡地址
        /// </summary>
        /// <returns></returns>
        public static string GetMacsString()
        {
            return string.Join(Formatter.COMMA, GetMacs());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static IList<string> GetMacs()
        {
            List<string> macs = new();

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                // 获取MAC地址
                byte[] macBytes = ni.GetPhysicalAddress().GetAddressBytes();
                if (macBytes.All(@byte => @byte == byte.MinValue))
                {
                    // 排除全0的空值
                    continue;
                }

                macs.Add(BitConverter.ToString(macBytes));
            }

            macs.Sort();
            return macs.AsReadOnly();
        }

        #endregion
    }
}