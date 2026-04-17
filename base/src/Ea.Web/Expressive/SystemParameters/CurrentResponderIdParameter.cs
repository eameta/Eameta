using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Expressive.SystemParameters;

namespace Ea.Web.Expressive.SystemParameters;

/// <summary>
/// 当前页面Id
/// </summary>
public sealed class CurrentResponderIdParameter : AbstractCombParameter
{
    /// <summary>
    /// 获取参数值
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        HttpContext httpContext = HttpContext.PeepCurrent();
        return httpContext == null ? Comb.Empty : httpContext.Request.ResponderId;
    }
}
