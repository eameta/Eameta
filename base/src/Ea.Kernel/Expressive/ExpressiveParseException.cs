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

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式解析异常
    /// </summary>
    [Serializable]
    public class ExpressiveParseException: ExpressiveException
    {
        /// <summary>
        /// 表达式解析异常
        /// </summary>
        /// <param name="message"></param>
        public ExpressiveParseException(string message): base(message)
        {            
        }

        /// <summary>
        /// 表达式解析异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ExpressiveParseException(string message, Exception innerException)
            : base(message, innerException)
        {            
        }

        /// <summary>
        /// 
        /// </summary>
        public string Markdown
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式解析异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ExpressiveParseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
