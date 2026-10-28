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
    /// 内核准备异常
    /// </summary>
    [Serializable]
    public class KernelPrepareException: EaException
    {
        private readonly bool renewKernel;

        /// <summary>
        /// 内核准备异常
        /// </summary>
        /// <param name="renewKernel"></param>
        public KernelPrepareException(bool renewKernel)
        {
            this.renewKernel = renewKernel;
        }

        /// <summary>
        /// 内核准备异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="renewKernel"></param>
        public KernelPrepareException(string message, bool renewKernel): base(message)
        {
            this.renewKernel = renewKernel;
        }

        /// <summary>
        /// 内核准备异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="exception"></param>
        /// <param name="renewKernel"></param>
        public KernelPrepareException(string message, Exception exception, bool renewKernel)
            : base(message, exception)
        {
            this.renewKernel = renewKernel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected KernelPrepareException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 是否重新创建内核
        /// </summary>
        public bool RenewKernel
        {
            get { return renewKernel; }
        }
    }
}
