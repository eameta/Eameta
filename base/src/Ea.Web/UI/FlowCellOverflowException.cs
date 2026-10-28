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

namespace Ea.Web.UI
{
    /// <summary>
    /// 浮动单元格分配溢出异常（一般是设置了不正常的跨度或者使用了与下一格连接造成的）
    /// </summary>
    [Serializable]
    [GuidAttribute("09e67003-608f-4cac-b80f-62d019c04875")] //0370e6098f60ac4cb80f62d019c04875
    public class FlowCellOverflowException: EaException
    {
        private readonly int expected;

        /// <summary>
        /// 浮动单元格分配溢出异常（一般是设置了不正常的跨度或者使用了与下一格连接造成的）
        /// </summary>
        /// <param name="expected"></param>
        public FlowCellOverflowException(int expected)
        {
            this.expected = expected;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected FlowCellOverflowException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 期望的宽度
        /// </summary>
        public int Expected
        {
            get { return expected; }
        }
    }
}
