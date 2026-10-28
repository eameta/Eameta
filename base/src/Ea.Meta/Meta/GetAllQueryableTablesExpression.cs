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

using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ea.Meta;

/// <summary>
/// 获取全部可查询的表
/// </summary>
[FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Design, ArgCount = 0, ArgOptional = 1)]
public sealed class GetAllQueryableTablesExpression : FunctionExpression
{
    /// <summary>
    /// 
    /// </summary>
    public const string TOKEN = "GetAllQueryableTables";

    /// <summary>
    /// 
    /// </summary>
    public GetAllQueryableTablesExpression()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public GetAllQueryableTablesExpression(Expression indented) : base(indented)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Expression Indented
    {
        get { return Children.Count > 0 ? Children[0] : null; }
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
        return new GetAllQueryableTablesExpression();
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
        bool indented = Indented?.Evaluate<bool>(runningContext, expressionContext) ?? false;

        var options = new JsonWriterOptions
        {
            Indented = indented,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        using var stream = new MemoryStream();
        Utf8JsonWriter writer = new Utf8JsonWriter(stream, options);

        writer.WriteStartObject();

        // 表
        foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
        {
            if (bentity.Type != BentityType.Normal || !bentity.Entity.HasIdField || bentity.IsChild || bentity.Fields.Count < 5)
            {
                // 排除非普通表、无主键表、子表、字段数小于5个的表
                continue;
            }

            var queryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, bentity.EntityName);
            if (queryOperation == null || !queryOperation.Check(runningContext, true))
            {
                // 排除无默认查询操作及无操作权限的表
                continue;
            }

            bentity.WriteQueryableJson(runningContext, writer);
        }

        writer.WriteEndObject();

        writer.Flush();

        return Encoding.UTF8.GetString(stream.ToArray());

    }
}
