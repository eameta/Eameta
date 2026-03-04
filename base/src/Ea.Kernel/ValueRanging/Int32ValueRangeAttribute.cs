using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int32ValueRangeAttribute: ValueRangeAttribute
    {
        private readonly int initial;
        private readonly int min;
        private readonly int max;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="initial"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public Int32ValueRangeAttribute(int initial, int min, int max)
        {
            this.initial = initial;
            this.min = min;
            this.max = max;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public int Initial
        {
            get { return initial; }
        }

        /// <summary>
        /// 最小值
        /// </summary>
        public int Min
        {
            get { return min; }
        }

        /// <summary>
        /// 最大值
        /// </summary>
        public int Max
        {
            get { return max; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override ValueRange ToRange(IRunningContext runningContext)
        {
            Int32ValueRange range = new Int32ValueRange();
            range.Initial = Initial;
            range.Min = Min;
            range.Max = Max;
            return range;
        }
    }
}
