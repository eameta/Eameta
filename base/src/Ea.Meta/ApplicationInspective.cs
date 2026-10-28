// Commercial License for Closed-Source Code of Eameta Middleware Platform
// Licensor: Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Licensee: Entity with usage right.
// Non-exclusive, non-transferable, non-sublicensable commercial license for internal use only.
// Prohibited: Distribute/modify/reverse-engineer closed-source code

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Ea.Data;
using Ea.Diagnostics;
using Ea.Operational;

namespace Ea;

/// <summary>
/// 
/// </summary>
sealed class ApplicationInspective : IInspective
{
    /// <summary>
    /// 获取诊断信息
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public string Inspect(IRunningContext runningContext)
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
        writer.WritePropertyName(nameof(Module));
        WriteModules(runningContext, writer);

        // 表
        writer.WritePropertyName(nameof(Bentity));
        WriteBentities(runningContext, writer);

        // 操作
        //WriteOperations(runningContext, writer);

        // 页面

        writer.WriteEndObject();

        writer.Flush();
        return Encoding.UTF8.GetString(stream.ToArray());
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    private static void WriteOperations(IRunningContext runningContext, Utf8JsonWriter writer)
    {
        var dl = CUtil.ToDictList<Type, Operation>(runningContext.Service<IOperationService>().GetModels(runningContext), operation => operation.GetType());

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
}
