using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 浮动单元格分配溢出异常（一般是设置了不正常的跨度或者使用了与下一格连接造成的）
    /// </summary>
    [Serializable]
    public class OneDimCellOverflowException: EaException
    {
        private readonly int expected;

        /// <summary>
        /// 浮动单元格分配溢出异常（一般是设置了不正常的跨度或者使用了与下一格连接造成的）
        /// </summary>
        /// <param name="expected"></param>
        public OneDimCellOverflowException(int expected)
        {
            this.expected = expected;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected OneDimCellOverflowException(SerializationInfo info, StreamingContext context)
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
