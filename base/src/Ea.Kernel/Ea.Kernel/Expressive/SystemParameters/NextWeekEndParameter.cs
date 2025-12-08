using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 下周末（通过全局配置来明确每周第一天是周日还是周一）
    /// </summary>
    public sealed class NextWeekEndParameter : AbstractDateTimeParameter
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
            int indexOfWeek = DateTimeUtil.GetIndexOfWeek(runningContext, date);
            return (indexOfWeek == 0 ? date : date.AddDays(-indexOfWeek)).AddDays(14).AddSeconds(-1);
        }
    }
}
