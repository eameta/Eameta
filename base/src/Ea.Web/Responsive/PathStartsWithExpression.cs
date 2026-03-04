using Ea.Data.FileStoring;
using Ea.Web.Data.File;
using System;

namespace Ea.Web.Responsive;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Web, ArgCount = 1)]
public sealed class PathStartsWithExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "PathStartsWith";


    /// <summary>
    /// 
    /// </summary>
    public PathStartsWithExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="segment"></param>
    public PathStartsWithExpression(Expression segment) : base(segment)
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
        return new PathStartsWithExpression();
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

        return httpContext.Request.Path.StartsWith(segment, StringComparison.OrdinalIgnoreCase)
            || httpContext.Request.UnrewritedPath.StartsWith(segment, StringComparison.OrdinalIgnoreCase);
    }

}
