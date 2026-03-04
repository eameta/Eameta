using Ea.Data.FileStoring;
using Ea.Web.Data.File;
using System;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Web, ArgCount = 1)]
public sealed class PathContainsExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "PathContains";


    /// <summary>
    /// 
    /// </summary>
    public PathContainsExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="segment"></param>
    public PathContainsExpression(Expression segment) : base(segment)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Segment
    {
        get { return Children[0]; }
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
        return new PathContainsExpression();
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
            return false;
        }

        string segment = Segment.Evaluate<string>(runningContext, expressionContext);
        if (string.IsNullOrEmpty(segment))
        {
            return true;
        }

        return httpContext.Request.Path.Contains(segment, StringComparison.OrdinalIgnoreCase)
            || httpContext.Request.UnrewritedPath.Contains(segment, StringComparison.OrdinalIgnoreCase);
    }

}
