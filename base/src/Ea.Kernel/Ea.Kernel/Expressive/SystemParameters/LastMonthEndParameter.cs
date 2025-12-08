using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 上月末
    /// </summary>
    public sealed class LastMonthEndParameter : AbstractDateTimeParameter
    {
        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            DateTime date = runningContext.StartingTime.Date;
            // 本月初减一秒
            return date.AddDays(1 - date.Day).AddSeconds(-1);
        }
    }
}
