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
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Ea.Properties;

namespace Ea.Service
{
    /// <summary>
    /// 服务异常
    /// </summary>
    [Serializable]
    [GuidAttribute("91d77403-03c2-4876-8b9a-5f1dafb5c499")] //0374d791c20376488b9a5f1dafb5c499
    public class ServiceException: EaException
    {
        /// <summary>
        /// 服务异常
        /// </summary>
        public ServiceException()
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="innerException"></param>
        public ServiceException(Exception innerException)
            : base(innerException)
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="message"></param>
        public ServiceException(string message) : base(message)
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ServiceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 服务异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ServiceException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
