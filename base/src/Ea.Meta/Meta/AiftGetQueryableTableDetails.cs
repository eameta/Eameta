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

using Ea.AI;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Operational;
using Ea.Properties;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ea.Meta;

/// <summary>
/// AI内置函数工具：获取多个指定可查询表的详情
/// </summary>
[Guid("1c8ca203-7c5c-4569-8208-8f2318730f76")] //03a28c1c5c7c694582088f2318730f76
public sealed class AiftGetQueryableTableDetails: AiInbuiltFuncTool
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="arguments"></param>
    /// <returns></returns>
    protected override async Task<string> ExecuteFunction(IRunningContext runningContext, JsonObject arguments)
    {
        string[] entityNames = arguments.Get<JsonArray>("entities").GetValues<string>();

        var options = new JsonWriterOptions
        {
            Indented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        using var stream = new MemoryStream();
        Utf8JsonWriter writer = new Utf8JsonWriter(stream, options);

        writer.WriteStartObject();

        // 表
        writer.WritePropertyName(nameof(Bentity));
        WriteBentities(runningContext, writer, entityNames);

        // 操作
        WriteOperations(runningContext, writer, entityNames);

        writer.WriteEndObject();

        writer.Flush();
        return await Task.FromResult(Encoding.UTF8.GetString(stream.ToArray()));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    /// <param name="entityNames"></param>
    private static void WriteBentities(IRunningContext runningContext, Utf8JsonWriter writer, string[] entityNames)
    {
        writer.WriteStartObject();
        foreach (string entityName in entityNames)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(entityName);
            bentity.WriteQueryableDetailJson(runningContext, writer);
        }
        writer.WriteEndObject();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    /// <param name="entityNames"></param>
    private static void WriteOperations(IRunningContext runningContext, Utf8JsonWriter writer, string[] entityNames)
    {
        HashSet<string> entityNameSet = new HashSet<string>(entityNames);
        var dl = new Dictionary<Type, List<Operation>>();
        foreach (BentityOperation operation in runningContext.Service<IOperationService>().GetOperations<BentityOperation>())
        {
            if (entityNameSet.Contains(operation.EntityName) && operation.Check(runningContext, true))
            {
                CUtil.EnsureList(dl, operation.GetType()).Add(operation);
            }
        }

        foreach (var kv in dl)
        {
            writer.WritePropertyName(kv.Key.Name);
            writer.WriteStartArray();
            foreach (Operation operation in kv.Value)
            {
                operation.ExportAiJson(runningContext, writer, false);
            }
            writer.WriteEndArray();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        Args.Add(new AiFuncToolArg()
        {
            Name = "entities",
            Id = Id.Xor(Comb.Parse("03a28c201321554cb602c4d9f7ee2873")),
            Type = AiFuncToolArgType.ArrayString,
            Description = "待查询表名数组",
            Required = true,
        });

        Args.InternalInitialize(runningContext);
    }
}
