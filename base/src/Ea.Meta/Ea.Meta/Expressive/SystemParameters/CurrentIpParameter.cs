using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 当前IP
    /// </summary>
    public sealed class CurrentIpParameter : AbstractStringParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public override int Length => IpBfield.MAX_LENGTH;

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return Principal.Current.Identity.Client.Ip?.ToString();
        }
    }
}
