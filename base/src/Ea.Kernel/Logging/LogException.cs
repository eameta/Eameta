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
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 日志异常
    /// </summary>
    [Serializable]
    public class LogException: EaException
    {
        /// <summary>
        /// 日志异常
        /// </summary>
        public LogException() : base(String.Empty)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="innerException"></param>
        public LogException(Exception innerException)
            : base((innerException == null ? String.Empty : innerException.Message), innerException)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="message"></param>
        public LogException(string message) : base(message)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public LogException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 日志异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected LogException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
