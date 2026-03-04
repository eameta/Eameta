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
