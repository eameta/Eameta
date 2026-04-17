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
using System.Net;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractClient: IClient
    {
        private string key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        protected AbstractClient(IPAddress ip, bool isLocal)
        {
            Ip = ip;
            IsLocal = isLocal;
        }

        /// <summary>
        /// 客户端唯一标识
        /// </summary>
        public string Key
        {
            get { return key ??= GetType().Name; }
        }

        /// <summary>
        /// 获取客户端显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? Key;
        }

        /// <summary>
        /// 
        /// </summary>
        public IPAddress Ip
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsLocal
        {
            get;
        }
    }
}
