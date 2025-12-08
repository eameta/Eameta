using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BentityValueRangeAttribute: ValueRangeAttribute
    {
        private readonly string initial;
        private readonly Type getterType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="initial"></param>
        /// <param name="getterType">可选类型获取器类型，实现<see cref="IBentityValueRangeBentityGetter"/>。</param>
        public BentityValueRangeAttribute(string initial, Type getterType)
        {
            this.initial = initial;
            this.getterType = getterType;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public string Initial
        {
            get { return initial; }
        }

        /// <summary>
        /// 可选类型获取器类型，实现<see cref="IBentityValueRangeBentityGetter"/>。
        /// </summary>
        public Type GetterType
        {
            get { return getterType; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override ValueRange ToRange(IRunningContext runningContext)
        {
            BentityValueRange range = new BentityValueRange();
            range.Initial = Initial;
            range.GetterType = GetterType;
            return range;
        }
    }
}
