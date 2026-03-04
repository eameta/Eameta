using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Web, ArgCount = 2)]
public sealed class HtmlDigestExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "HtmlDigest";

    /// <summary>
    /// 
    /// </summary>
    public HtmlDigestExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="html"></param>
    /// <param name="length"></param>
    public HtmlDigestExpression(Expression html, Expression length) : base(html, length)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Html
    {
        get { return Children[0]; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Length
    {
        get { return Children[1]; }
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
        return new HtmlDigestExpression();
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
        string html = Html.EvaluateInternal<string>(runningContext, expressionContext);
        int length = Length.EvaluateInternal<int>(runningContext, expressionContext);
        return HtmlDigest.Digest(html, length);
    }
}
