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

namespace Ea
{
    /// <summary>
    /// 代码错误导致的异常，一般不捕捉本异常，以便于及时发现错误。
    /// </summary>
    [Serializable]
    public class CodeException: EaException
    {
        /// <summary>
        /// 代码错误导致的异常，一般不捕捉本异常，以便于及时发现错误。
        /// </summary>
        /// <param name="message"></param>
        public CodeException(string message): base(message)
        {
        }

        /// <summary>
        /// 代码错误导致的异常，一般不捕捉本异常，以便于及时发现错误。
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public CodeException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected CodeException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
