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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json;

/// <summary>
/// 
/// </summary>
[FunctionExpression(TOKEN, typeof(decimal[]), Category = FunctionCategory.Json, ArgCount = 1)]
public sealed class JsonToDecimalArrayExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "JsonToDecimalArray";

    /// <summary>
    /// 
    /// </summary>
    public JsonToDecimalArrayExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="arg"></param>
    public JsonToDecimalArrayExpression(Expression arg) : base(arg)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Arg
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
        return new JsonToDecimalArrayExpression();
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
        JsonNode arg = Arg.EvaluateInternal<JsonNode>(runningContext, expressionContext);
        return arg.AsArray().GetValues<decimal>();
    }
}
