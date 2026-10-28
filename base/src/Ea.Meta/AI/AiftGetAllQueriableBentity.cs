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
using Ea.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI内置函数工具：获取全部可查询表
/// </summary>
[GuidAttribute("c18ba203-5650-4731-a309-c0bf328d470a")] //03a28bc150563147a309c0bf328d470a
public sealed class AiftGetAllQueriableBentity: AiInbuiltFuncTool
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="arguments"></param>
    /// <returns></returns>
    protected override async Task<string> ExecuteFunction(IRunningContext runningContext, JsonObject arguments)
    {
        var options = new JsonWriterOptions
        {
            Indented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        using var stream = new MemoryStream();
        Utf8JsonWriter writer = new Utf8JsonWriter(stream, options);

        writer.WriteStartObject();

        // 模块组
        writer.WritePropertyName(nameof(ModuleGroup));
        WriteModuleGroups(runningContext, writer);

        // 模块
        writer.WritePropertyName(nameof(Ea.Module));
        WriteModules(runningContext, writer);

        // 表
        writer.WritePropertyName(nameof(Bentity));
        WriteBentities(runningContext, writer);

        writer.WriteEndObject();

        writer.Flush();
        return await Task.FromResult(Encoding.UTF8.GetString(stream.ToArray()));
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    private static void WriteModuleGroups(IRunningContext runningContext, Utf8JsonWriter writer)
    {
        writer.WriteStartArray();
        foreach (ModuleGroup moduleGroup in runningContext.Service<IModuleGroupService>().GetModels(runningContext))
        {
            moduleGroup.ExportAiJson(runningContext, writer, false);
        }
        writer.WriteEndArray();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    private static void WriteModules(IRunningContext runningContext, Utf8JsonWriter writer)
    {
        writer.WriteStartArray();
        foreach (Module module in runningContext.Service<IModuleService>().GetModels(runningContext))
        {
            module.ExportAiJson(runningContext, writer, false);
        }
        writer.WriteEndArray();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    private static void WriteBentities(IRunningContext runningContext, Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
        {
            if (bentity.Type == BentityType.IntId || bentity.Type == BentityType.Automatic || !bentity.Entity.HasIdField)
            {
                continue;
            }

            bentity.ExportAiBriefJson(runningContext, writer);
        }
        writer.WriteEndObject();
    }
}
