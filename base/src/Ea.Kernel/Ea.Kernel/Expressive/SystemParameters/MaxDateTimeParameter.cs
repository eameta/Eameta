using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 日期时间最大值
    /// </summary>
    public sealed class MaxDateTimeParameter : AbstractDateTimeParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly string NAME = BuildName(typeof(MaxDateTimeParameter));

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return DateTimeUtil.MaxValue;
        }
    }
}
