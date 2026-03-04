using Ea.Data.FileStoring;
using Ea.Web.Data.File;
using System;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Web, ArgCount = 0)]
public sealed class GetPathBaseExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "GetPathBase";


    /// <summary>
    /// 
    /// </summary>
    public GetPathBaseExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    protected override string Token
    {
        get { return TOKEN; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override Expression Create()
    {
        return new GetPathBaseExpression();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="resultType"></param>
    /// <returns></returns>
    protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
    {
        HttpContext httpContext = HttpContext.PeepCurrent();
        if (httpContext == null)
        {
            return null;
        }

        return httpContext.Request.PathBase;
    }
}
