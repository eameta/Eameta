// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
