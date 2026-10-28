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

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Ea.AI;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Operational;
using static Ea.Mcp.McpServer;

namespace Ea.Mcp;

/// <summary>
/// MCP 元数据工具的语义实现：<c>list_entities</c> / <c>get_entity_schema</c> / <c>search_metadata</c>。
/// <para>
/// 与 <see cref="McpServer"/> 的分工：<see cref="McpServer"/> 是端点的总体入口（协议协商、header 校验、RPC 分派与工具清单发布），
/// 本类型只承载这三个工具的取数与 JSON 组装；工具的对外契约（短键、权限校验、返回结构）见 <see cref="McpServer"/> 的说明。
/// </para>
/// </summary>
internal static class McpMetadataTools
{
    /// <summary>
    /// 列出当前身份可访问的表单/实体。
    /// </summary>
    /// <param name="category">可选的模块分类名（模块名或显示名），为空表示不筛选。</param>
    /// <returns>JSON 文本。</returns>
    internal static string ListEntities(string category)
    {
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            IList<Bentity> entities = GetAccessibleBentities(runningContext, category);

            return WriteJson(writer =>
            {
                writer.WriteStartObject();
                if (!string.IsNullOrEmpty(category))
                {
                    writer.WriteString(ArgumentCategory, category);
                }

                writer.WriteNumber("count", entities.Count);
                writer.WritePropertyName("entities");
                writer.WriteStartArray();
                foreach (Bentity bentity in entities)
                {
                    writer.WriteStartObject();
                    WriteEntityBriefProperties(runningContext, writer, bentity);
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            });
        }
    }

    /// <summary>
    /// 获取指定表单/实体的详细元数据。
    /// <para>
    /// 字段以实体字段（EntityField）为准，显示名、描述与枚举值取自业务字段（Bfield）；
    /// 引用关系（<c>references</c>）取自实体引用（<see cref="EntitySicite"/> / <see cref="EntityBicite"/> / <see cref="EntityIntCite"/>），
    /// 一个字段可能同时属于多个引用，故按引用逐条列出：单表引用（sicite / intcite）给出单值 <c>entity</c>，
    /// 多表引用（bicite）给出 <c>entities</c>（点选目标）、<c>targetTags</c>（目标标签短键）与 <c>targetCount</c>（详见 <see cref="WriteFieldReferences"/>）；
    /// 并附主键、表描述，以及该表上当前身份可执行的全部查询操作（同一张表可能配置多个查询操作，各自权限与可读字段范围不同）。
    /// </para>
    /// <para>
    /// 对外只暴露短键（<see cref="Entity.ShortKey"/> 等），不暴露真实表名与列名。
    /// </para>
    /// </summary>
    /// <param name="shortKey">表单/实体短键。</param>
    /// <returns>JSON 文本；不可访问或不存在时返回说明文本。</returns>
    internal static string GetEntitySchema(string shortKey)
    {
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            Entity entity = runningContext.Service<IEntityService>().GetByShortKey(shortKey);

            Bentity bentity;
            if (!runningContext.Service<IBentityService>().TryGet(entity.Name, out bentity) || bentity == null)
            {
                return "未知的表单/实体：" + shortKey;
            }

            List<QueryOperation> queryOperations = GetAccessibleQueryOperations(runningContext, bentity.EntityName);
            if (queryOperations.Count == 0)
            {
                return "当前身份不可查询该表单/实体（没有通过权限校验的查询操作）：" + shortKey;
            }

            return WriteJson(writer =>
            {
                writer.WriteStartObject();

                // 实体简要信息平铺在根对象上（只写属性，不开子对象）
                WriteEntityBriefProperties(runningContext, writer, bentity);

                // 主键
                EntityField idField = bentity.Entity.IdField;
                writer.WritePropertyName("primaryKey");
                writer.WriteStartObject();
                writer.WriteBoolean("hasId", bentity.Entity.HasIdField);
                if (idField != null)
                {
                    writer.WriteString("name", idField.ShortKey);
                    writer.WriteString("dataType", idField.DataType.ToString());
                }

                writer.WriteEndObject();

                // 字段：以实体字段（EntityField）为准，业务字段（Bfield）补充架构信息
                writer.WritePropertyName("fields");
                writer.WriteStartArray();
                foreach (EntityField field in bentity.Entity.Fields)
                {
                    WriteField(runningContext, writer, bentity, field);
                }

                writer.WriteEndArray();

                // 查询操作
                writer.WritePropertyName("queryOperations");
                writer.WriteStartArray();
                foreach (QueryOperation operation in queryOperations)
                {
                    WriteQueryOperation(runningContext, writer, bentity, operation);
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            });
        }
    }

    /// <summary>
    /// 写出一个查询操作：短键（name）、类型、显示名、是否默认、描述，以及该操作声明的可读字段范围（字段同样以短键表示）。
    /// <para>
    /// 同一张表可能配置多个查询操作，各自的可读字段范围不同；此处列出的操作均已通过当前身份的权限校验。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="bentity">操作所属表单/实体。</param>
    /// <param name="operation">查询操作。</param>
    private static void WriteQueryOperation(IRunningContext runningContext, Utf8JsonWriter writer, Bentity bentity, QueryOperation operation)
    {
        writer.WriteStartObject();
        writer.WriteString("name", operation.ShortKey);
        writer.WriteString("type", operation.GetType().Name);
        writer.WriteString("displayName", operation.FullDisplayName.Get(runningContext));
        writer.WriteBoolean("isDefault", operation.IsDefault(runningContext));
        if (!string.IsNullOrEmpty(operation.ModelComment))
        {
            writer.WriteString("comment", operation.ModelComment);
        }

        // 可读字段：包含全部时按表字段全集展开并剔除排除项，否则取包含清单；对外只输出短键（不暴露真实列名）
        writer.WritePropertyName("readableFields");
        writer.WriteStartArray();

        var readables = operation.Readables;
        if (readables.Fields.IsIncludeAll)
        {
            foreach (EntityField field in bentity.Entity.Fields)
            {
                if (readables.Fields.Excludes != null && System.Linq.Enumerable.Contains(readables.Fields.Excludes, field.Name))
                {
                    continue;
                }

                writer.WriteStringValue(field.ShortKey);
            }
        }
        else if (readables.Fields.Includes != null)
        {
            foreach (string name in readables.Fields.Includes)
            {
                // 配置里记的是实体字段名（真实列名），映射为短键后再输出；字段不存在时跳过。
                EntityField field;
                if (bentity.Entity.Fields.TryGet(name, out field))
                {
                    writer.WriteStringValue(field.ShortKey);
                }
            }
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    /// <summary>
    /// 按关键词搜索当前身份可访问的表单/实体、字段、查询操作、所属模块与实体标签。
    /// <para>
    /// 关键词只匹配对外可见的信息（短键、显示名、描述），不按真实表名/列名/标签名匹配，避免侧信道确认表结构；
    /// 命中来源分别标注：实体自身（<c>entityMatched</c>）、所属模块（<c>moduleMatched</c>）、实体标签（<c>tagMatched</c>，
    /// 命中的标签以短键列于 <c>matchedTags</c>）。
    /// </para>
    /// <para>
    /// 模块按短键与显示名匹配（与 <c>list_entities</c> 的分类筛选同源）；实体标签按标签短键（<see cref="IEntityTag.ShortKey"/>）与显示名匹配。
    /// </para>
    /// </summary>
    /// <param name="keyword">关键词。</param>
    /// <returns>JSON 文本。</returns>
    internal static string SearchMetadata(string keyword)
    {
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            List<MetadataMatch> matches = new List<MetadataMatch>();

            // 标签管理器：仅在首次遇到带标签的实体时按需取一次（见 MatchEntityTags）。
            EntityTagManager tagManager = null;

            foreach (Bentity bentity in GetAccessibleBentities(runningContext, null))
            {
                MetadataMatch match = new MetadataMatch();
                match.Entity = bentity;
                // 关键词只匹配对外可见的信息（短键、显示名、描述），不按真实表名/列名匹配，避免侧信道确认表结构。
                match.EntityMatched = Contains(bentity.Entity.ShortKey, keyword)
                    || Contains(bentity.DisplayName.Get(runningContext), keyword)
                    || Contains(bentity.ModelComment, keyword);

                // 所属模块（短键、显示名）同样作为命中来源，便于按业务分类定位数据。
                match.ModuleMatched = bentity.Module != null
                    && (Contains(bentity.Module.ShortKey, keyword)
                        || Contains(bentity.Module.DisplayName.Get(runningContext), keyword));

                // 实体标签（短键、显示名）同样是命中来源；真实标签名不参与匹配。
                if (bentity.Entity.Tags != null && bentity.Entity.Tags.Length > 0)
                {
                    if (tagManager == null)
                    {
                        tagManager = runningContext.Service<IEntityService>().Configurator.TagManager;
                    }

                    match.TagMatched = MatchEntityTags(runningContext, tagManager, bentity.Entity.Tags, keyword, match.MatchedTags);
                }

                foreach (EntityField field in bentity.Entity.Fields)
                {
                    Bfield bfield;
                    bentity.Fields.TryGetByEntityItem(field.Name, out bfield);
                    bool matched = Contains(field.ShortKey, keyword);
                    if (!matched && bfield != null)
                    {
                        matched = Contains(bfield.DisplayName.Get(runningContext), keyword)
                            || Contains(bfield.ModelComment, keyword);
                    }

                    if (matched)
                    {
                        match.Fields.Add(field);
                    }
                }

                foreach (QueryOperation operation in GetAccessibleQueryOperations(runningContext, bentity.EntityName))
                {
                    if (Contains(operation.FullDisplayName.Get(runningContext), keyword)
                        || Contains(operation.ModelComment, keyword))
                    {
                        match.Operations.Add(operation);
                    }
                }

                if (match.EntityMatched || match.ModuleMatched || match.TagMatched || match.Fields.Count > 0 || match.Operations.Count > 0)
                {
                    matches.Add(match);
                }
            }

            return WriteJson(writer =>
            {
                writer.WriteStartObject();
                writer.WriteString(ArgumentKeyword, keyword);
                writer.WriteNumber("count", matches.Count);
                writer.WritePropertyName("matches");
                writer.WriteStartArray();
                foreach (MetadataMatch match in matches)
                {
                    writer.WriteStartObject();
                    writer.WriteString("name", match.Entity.Entity.ShortKey);
                    writer.WriteString("displayName", match.Entity.DisplayName.Get(runningContext));
                    if (match.Entity.Module != null)
                    {
                        writer.WriteString("module", match.Entity.Module.ShortKey);
                    }

                    if (!string.IsNullOrEmpty(match.Entity.ModelComment))
                    {
                        writer.WriteString("comment", match.Entity.ModelComment);
                    }

                    if (match.EntityMatched)
                    {
                        writer.WriteBoolean("entityMatched", true);
                    }

                    if (match.ModuleMatched)
                    {
                        writer.WriteBoolean("moduleMatched", true);
                    }

                    if (match.TagMatched)
                    {
                        writer.WriteBoolean("tagMatched", true);
                    }

                    if (match.MatchedTags.Count > 0)
                    {
                        writer.WritePropertyName("matchedTags");
                        writer.WriteStartArray();
                        foreach (string tagShortKey in match.MatchedTags)
                        {
                            writer.WriteStringValue(tagShortKey);
                        }

                        writer.WriteEndArray();
                    }

                    if (match.Fields.Count > 0)
                    {
                        writer.WritePropertyName("fields");
                        writer.WriteStartArray();
                        foreach (EntityField field in match.Fields)
                        {
                            WriteField(runningContext, writer, match.Entity, field);
                        }

                        writer.WriteEndArray();
                    }

                    if (match.Operations.Count > 0)
                    {
                        writer.WritePropertyName("queryOperations");
                        writer.WriteStartArray();
                        foreach (QueryOperation operation in match.Operations)
                        {
                            WriteQueryOperation(runningContext, writer, match.Entity, operation);
                        }

                        writer.WriteEndArray();
                    }

                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            });
        }
    }

    /// <summary>
    /// 判断实体标签中是否有与关键词匹配的：只匹配对外可见的标签短键（<see cref="IEntityTag.ShortKey"/>）与显示名，
    /// <b>真实标签名不参与匹配</b>；命中的标签短键追加到 <paramref name="matchedShortKeys"/>（去重）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="tagManager">标签管理器。</param>
    /// <param name="tagNames">实体所属标签名（<see cref="IEntityTag.Name"/>）。</param>
    /// <param name="keyword">关键词。</param>
    /// <param name="matchedShortKeys">命中的标签短键（追加、去重）。</param>
    /// <returns>存在命中的标签时返回 true。</returns>
    private static bool MatchEntityTags(IRunningContext runningContext, EntityTagManager tagManager, string[] tagNames, string keyword, List<string> matchedShortKeys)
    {
        bool matched = false;
        IEntityTag tag;
        foreach (string tagName in tagNames)
        {
            if (string.IsNullOrEmpty(tagName) || !tagManager.TryGet(tagName, out tag))
            {
                continue;
            }

            if (!Contains(tag.ShortKey, keyword) && !Contains(tag.GetDisplayName(runningContext), keyword))
            {
                continue;
            }

            matched = true;
            if (!matchedShortKeys.Contains(tag.ShortKey))
            {
                matchedShortKeys.Add(tag.ShortKey);
            }
        }

        return matched;
    }

    /// <summary>
    /// 把表单/实体的简要信息写为<b>当前对象上的属性</b>：name（短键）、displayName、type、module（短键）、comment。
    /// <para>
    /// 本方法只写属性，不负责开关对象：由调用方决定这段属性是独立数组元素（如 <c>list_entities</c> 的 entities 元素，
    /// 见 <see cref="ListEntities"/>）还是既有对象的属性（如 <c>get_entity_schema</c> 的根对象，见 <see cref="GetEntitySchema"/>）。
    /// 若本方法自行开关对象，则在根对象内会因缺少属性名而触发 Utf8JsonWriter 的
    /// “Cannot write the start of an object or array without a property name”。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="bentity">表单/实体。</param>
    private static void WriteEntityBriefProperties(IRunningContext runningContext, Utf8JsonWriter writer, Bentity bentity)
    {
        writer.WriteString("name", bentity.Entity.ShortKey);
        writer.WriteString("displayName", bentity.DisplayName.Get(runningContext));
        writer.WriteString("type", bentity.Type.ToString());
        if (bentity.Module != null)
        {
            writer.WriteString("module", bentity.Module.ShortKey);
        }

        if (!string.IsNullOrEmpty(bentity.ModelComment))
        {
            writer.WriteString("comment", bentity.ModelComment);
        }
    }

    /// <summary>
    /// 写出一个字段：短键（name）、类型与是否必填以实体字段（EntityField）为准；显示名、描述与枚举值取自业务字段（Bfield）；
    /// 引用关系取自实体引用（见 <see cref="WriteFieldReferences"/>：单表引用给出 <c>entity</c>，多表引用给出 <c>entities</c>/<c>targetTags</c>/<c>targetCount</c>），
    /// 故一个字段可能产出多条 <c>references</c>。
    /// <para>
    /// 对外只输出短键（不暴露真实列名）。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="bentity">字段所属表单/实体。</param>
    /// <param name="field">实体字段。</param>
    private static void WriteField(IRunningContext runningContext, Utf8JsonWriter writer, Bentity bentity, EntityField field)
    {
        Bfield bfield;
        bentity.Fields.TryGetByEntityItem(field.Name, out bfield);

        writer.WriteStartObject();
        writer.WriteString("name", field.ShortKey);
        if (bfield != null)
        {
            writer.WriteString("displayName", bfield.DisplayName.Get(runningContext));
        }

        writer.WriteString("dataType", field.DataType.ToString());
        writer.WriteBoolean("required", !field.Nullable);
        if (field.Unique)
        {
            writer.WriteBoolean("unique", true);
        }

        if (bfield != null && !string.IsNullOrEmpty(bfield.ModelComment))
        {
            writer.WriteString("comment", bfield.ModelComment);
        }

        if (bfield is EnumBfield enumBfield)
        {
            writer.WritePropertyName("enumValues");
            writer.WriteStartObject();
            foreach (object enumValue in EnumUtil.GetSingles(enumBfield.EnumType))
            {
                writer.WriteString(Convert.ToString(enumValue, CultureInfo.InvariantCulture), runningContext.GetString(enumValue));
            }

            writer.WriteEndObject();
        }

        // 引用关系取自实体引用（EntitySicite / EntityBicite / EntityIntCite）：同一字段可能承载多个引用
        // （例如既是多表引用（多态）的目标主键字段，又是另一个单表引用的主键字段），故输出为数组。
        WriteFieldReferences(runningContext, writer, bentity.Entity, field);

        writer.WriteEndObject();
    }

    /// <summary>
    /// 写出一个字段所承载的<b>实体引用</b>（<c>references</c> 数组）：遍历实体上配置的引用单表（<see cref="EntitySicite"/>）、
    /// 引用多表（<see cref="EntityBicite"/>）与引用字典（<see cref="EntityIntCite"/>），凡该字段参与的引用各产出一条记录。
    /// <para>
    /// 单表引用（sicite / intcite）的目标唯一，记录形如 <c>{ kind: "sicite|intcite", role: "id", entity: 目标实体短键 }</c>。
    /// </para>
    /// <para>
    /// 多表引用（bicite）是多态引用，记录形如
    /// <c>{ kind: "bicite", role: "id|target", entities: [点选目标短键…], targetTags: [标签短键…], targetCount: 目标总数 }</c>：
    /// <c>entities</c> 只列人工点选的目标，<b>标签型目标不展开</b>（表标签按设计可随业务增长自动扩大，一个标签下的表可能很多），
    /// 改以 <c>targetTags</c>（标签短键，见 <see cref="IEntityTag.ShortKey"/>）说明目标所属分类、以 <c>targetCount</c>（含标签展开项）反映目标规模；
    /// <c>role</c> 按字段在该引用中的角色区分：id 字段存放目标表 Sn、target 字段存放目标表主键（同一字段两者兼具时按 <c>target</c> 计）。
    /// </para>
    /// <para>
    /// 与既有约定一致：目标一律以短键暴露（标签亦只用短键，不回退真实标签名）；
    /// 该字段不参与任何引用时不写 <c>references</c> 属性。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文（用于解析标签短键）。</param>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="entity">字段所属实体。</param>
    /// <param name="field">实体字段。</param>
    private static void WriteFieldReferences(IRunningContext runningContext, Utf8JsonWriter writer, Entity entity, EntityField field)
    {
        List<FieldReference> references = new List<FieldReference>();

        // 标签短键解析用的标签管理器：仅在确实配置了目标标签时按需取一次（见 GetTargetTagShortKeys）。
        EntityTagManager tagManager = null;

        foreach (EntitySicite sicite in entity.Sicites)
        {
            if (!sicite.IsIncludeField(field.Name))
            {
                continue;
            }

            references.Add(FieldReference.Single("sicite", "id", sicite.TargetEntity.ShortKey));
        }

        foreach (EntityBicite bicite in entity.Bicites)
        {
            if (!bicite.IsIncludeField(field.Name))
            {
                continue;
            }

            // 角色按 XML 持久化字段名判定（LocalTargetField 仅在 Initialize 之后才有值）。
            string role = bicite.LocalTargetFieldName == field.Name ? "target" : "id";

            // 只列人工点选的目标：标签展开项（FromTag）不展开，改由 targetTags 表达其分类、targetCount 表达规模。
            List<string> targets = new List<string>();
            foreach (EntityBiciteItem item in bicite.Items)
            {
                if (!item.FromTag)
                {
                    targets.Add(item.TargetEntity.ShortKey);
                }
            }

            if (tagManager == null && bicite.TargetTags != null && bicite.TargetTags.Length > 0)
            {
                tagManager = runningContext.Service<IEntityService>().Configurator.TagManager;
            }

            references.Add(FieldReference.Multiple(
                "bicite",
                role,
                targets,
                GetTargetTagShortKeys(tagManager, bicite.TargetTags),
                bicite.Items.Count));
        }

        foreach (EntityIntCite intCite in entity.IntCites)
        {
            if (!intCite.IsIncludeField(field.Name))
            {
                continue;
            }

            references.Add(FieldReference.Single("intcite", "id", intCite.TargetEntity.ShortKey));
        }

        if (references.Count == 0)
        {
            return;
        }

        writer.WritePropertyName("references");
        writer.WriteStartArray();
        foreach (FieldReference reference in references)
        {
            writer.WriteStartObject();
            writer.WriteString("kind", reference.Kind);
            writer.WriteString("role", reference.Role);
            if (reference.IsMultiple)
            {
                // 多表引用：entities 只列点选目标，标签型目标改由 targetTags（短键）与 targetCount 表达。
                writer.WritePropertyName("entities");
                writer.WriteStartArray();
                foreach (string target in reference.Entities)
                {
                    writer.WriteStringValue(target);
                }

                writer.WriteEndArray();

                writer.WritePropertyName("targetTags");
                writer.WriteStartArray();
                foreach (string tagShortKey in reference.TargetTags)
                {
                    writer.WriteStringValue(tagShortKey);
                }

                writer.WriteEndArray();

                writer.WriteNumber("targetCount", reference.TargetCount);
            }
            else
            {
                // 单表引用：目标唯一。
                writer.WriteString("entity", reference.Entity);
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();
    }

    /// <summary>
    /// 把引用多表字段配置的目标标签（<see cref="IEntityTag.Name"/>）解析为标签短键（<see cref="IEntityTag.ShortKey"/>）。
    /// <para>
    /// 与既有约定一致：标签未注册时跳过该标签，<b>不回退真实标签名</b>；结果去重并保持配置顺序。
    /// </para>
    /// </summary>
    /// <param name="tagManager">标签管理器；仅在存在目标标签时由调用方取用，可能为 null。</param>
    /// <param name="targetTags">配置的目标标签名；可能为 null。</param>
    /// <returns>标签短键集合。</returns>
    private static List<string> GetTargetTagShortKeys(EntityTagManager tagManager, string[] targetTags)
    {
        List<string> shortKeys = new List<string>();
        if (tagManager == null || targetTags == null)
        {
            return shortKeys;
        }

        IEntityTag tag;
        foreach (string tagName in targetTags)
        {
            if (string.IsNullOrEmpty(tagName))
            {
                continue;
            }

            if (tagManager.TryGet(tagName, out tag) && !shortKeys.Contains(tag.ShortKey))
            {
                shortKeys.Add(tag.ShortKey);
            }
        }

        return shortKeys;
    }

    /// <summary>
    /// 取当前身份可访问的表单/实体。
    /// <para>
    /// “可访问”以查询操作（QueryOperation）的权限校验为准：普通表、非子表、有主键，且至少存在一个通过校验的查询操作。
    /// 校验走 <see cref="Principal.Current"/>，即本次 MCP 调用注入的平台身份。
    /// </para>
    /// <para>
    /// 名称对外一律以短键（<see cref="Entity.ShortKey"/>）表示，不回退真实表名。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="category">可选的模块分类名，为空表示不筛选。</param>
    /// <returns>可访问的表单/实体集合。</returns>
    private static IList<Bentity> GetAccessibleBentities(IRunningContext runningContext, string category)
    {
        HashSet<string> queryableEntityNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (BentityOperation operation in runningContext.Service<IOperationService>().GetOperations<BentityOperation>())
        {
            if (operation is QueryOperation && operation.Check(runningContext, true))
            {
                queryableEntityNames.Add(operation.EntityName);
            }
        }

        List<Bentity> result = new List<Bentity>();
        foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
        {
            if (bentity.Type != BentityType.Normal || !bentity.Entity.HasIdField || bentity.IsChild)
            {
                continue;
            }

            if (!queryableEntityNames.Contains(bentity.EntityName))
            {
                continue;
            }

            if (!MatchCategory(runningContext, bentity, category))
            {
                continue;
            }

            result.Add(bentity);
        }

        return result;
    }

    /// <summary>
    /// 取指定表上当前身份可执行的查询操作（同一张表可能有多个，各自的权限与可读字段范围不同）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="entityName">表单/实体名。</param>
    /// <returns>可执行的查询操作集合。</returns>
    internal static List<QueryOperation> GetAccessibleQueryOperations(IRunningContext runningContext, string entityName)
    {
        List<QueryOperation> result = new List<QueryOperation>();
        foreach (BentityOperation operation in BentityOperation.GetAll(runningContext, entityName))
        {
            if (operation is QueryOperation queryOperation && queryOperation.Check(runningContext, true))
            {
                result.Add(queryOperation);
            }
        }

        return result;
    }

    /// <summary>
    /// 判断表单/实体是否属于给定分类（模块名或模块显示名，子串匹配）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="bentity">表单/实体。</param>
    /// <param name="category">分类名。</param>
    /// <returns>属于该分类时返回 true。</returns>
    private static bool MatchCategory(IRunningContext runningContext, Bentity bentity, string category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return true;
        }

        if (bentity.Module == null)
        {
            return false;
        }

        return Contains(bentity.Module.DisplayName.Get(runningContext), category);
    }

    /// <summary>
    /// 判断文本是否包含关键词（大小写不敏感）。
    /// </summary>
    /// <param name="source">待匹配文本。</param>
    /// <param name="keyword">关键词。</param>
    /// <returns>包含时返回 true。</returns>
    private static bool Contains(string source, string keyword)
    {
        return !string.IsNullOrEmpty(source)
            && source.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>
    /// 关键词搜索的中间结果。
    /// </summary>
    private sealed class MetadataMatch
    {
        /// <summary>
        /// 命中的表单/实体。
        /// </summary>
        public Bentity Entity { get; set; }

        /// <summary>
        /// 表单/实体自身（短键、显示名、描述）是否命中。
        /// </summary>
        public bool EntityMatched { get; set; }

        /// <summary>
        /// 表单/实体所属模块（短键、显示名）是否命中。
        /// </summary>
        public bool ModuleMatched { get; set; }

        /// <summary>
        /// 表单/实体的标签（短键、显示名）是否命中。
        /// </summary>
        public bool TagMatched { get; set; }

        /// <summary>
        /// 命中的标签短键（<see cref="IEntityTag.ShortKey"/>，去重）。
        /// </summary>
        public List<string> MatchedTags { get; } = new List<string>();

        /// <summary>
        /// 命中的字段。
        /// </summary>
        public List<EntityField> Fields { get; } = new List<EntityField>();

        /// <summary>
        /// 命中的查询操作。
        /// </summary>
        public List<QueryOperation> Operations { get; } = new List<QueryOperation>();
    }

    /// <summary>
    /// 字段所承载的一条实体引用：引用种类（<c>sicite</c> / <c>bicite</c> / <c>intcite</c>）与字段在该引用中的角色（<c>id</c> / <c>target</c>）。
    /// <para>
    /// 按引用基数分两种形状：单表引用（sicite / intcite，目标唯一）只用 <see cref="Entity"/>；
    /// 多表引用（bicite，多态）只用 <see cref="Entities"/>（点选目标）、<see cref="TargetTags"/>（目标标签短键）与 <see cref="TargetCount"/>（目标总数）。
    /// </para>
    /// </summary>
    private sealed class FieldReference
    {
        private readonly bool multiple;

        /// <summary>
        /// 构造一条实体引用记录。
        /// </summary>
        /// <param name="kind">引用种类。</param>
        /// <param name="role">字段在该引用中的角色。</param>
        /// <param name="multiple">是否为多表引用（决定记录形状）。</param>
        private FieldReference(string kind, string role, bool multiple)
        {
            Kind = kind;
            Role = role;
            this.multiple = multiple;
        }

        /// <summary>
        /// 引用种类：<c>sicite</c>（引用单表）、<c>bicite</c>（引用多表）、<c>intcite</c>（引用字典）。
        /// </summary>
        public string Kind { get; }

        /// <summary>
        /// 字段在该引用中的角色：<c>id</c>（存放目标行主键）或 <c>target</c>（存放目标表 Sn，仅 bicite）。
        /// </summary>
        public string Role { get; }

        /// <summary>
        /// 是否为多表引用（多表引用写出 <c>entities</c>/<c>targetTags</c>/<c>targetCount</c>，单表引用写出 <c>entity</c>）。
        /// </summary>
        public bool IsMultiple
        {
            get { return multiple; }
        }

        /// <summary>
        /// 单表引用的目标实体短键。
        /// </summary>
        public string Entity { get; private set; }

        /// <summary>
        /// 多表引用的点选目标实体短键（可能含空值，写出时跳过）；单表引用为 null。
        /// </summary>
        public IEnumerable<string> Entities { get; private set; }

        /// <summary>
        /// 多表引用的目标标签短键（可能为空集合）；单表引用为 null。
        /// </summary>
        public IEnumerable<string> TargetTags { get; private set; }

        /// <summary>
        /// 多表引用的目标总数（含目标标签展开出的表）。
        /// </summary>
        public int TargetCount { get; private set; }

        /// <summary>
        /// 构造一条单表引用记录（sicite / intcite：目标唯一）。
        /// </summary>
        /// <param name="kind">引用种类。</param>
        /// <param name="role">字段在该引用中的角色。</param>
        /// <param name="entity">目标实体短键。</param>
        /// <returns>引用记录。</returns>
        public static FieldReference Single(string kind, string role, string entity)
        {
            return new FieldReference(kind, role, false) { Entity = entity };
        }

        /// <summary>
        /// 构造一条多表引用记录（bicite：多态，可含目标标签）。
        /// </summary>
        /// <param name="kind">引用种类。</param>
        /// <param name="role">字段在该引用中的角色。</param>
        /// <param name="entities">人工点选的目标实体短键（可能含空值）。</param>
        /// <param name="targetTags">目标标签短键。</param>
        /// <param name="targetCount">目标总数（含目标标签展开出的表）。</param>
        /// <returns>引用记录。</returns>
        public static FieldReference Multiple(string kind, string role, IEnumerable<string> entities, IEnumerable<string> targetTags, int targetCount)
        {
            return new FieldReference(kind, role, true)
            {
                Entities = entities,
                TargetTags = targetTags,
                TargetCount = targetCount,
            };
        }
    }
}
