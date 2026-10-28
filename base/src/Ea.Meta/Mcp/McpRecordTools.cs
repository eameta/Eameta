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
/// MCP 记录数据工具的语义实现：<c>query_records</c> / <c>get_record</c> / <c>aggregate_records</c>。
/// <para>
/// 与 <see cref="McpServer"/> 的分工：<see cref="McpServer"/> 是端点的总体入口（协议协商、header 校验、RPC 分派与工具清单发布），
/// 本类型只承载这三个工具的取数与 JSON 组装；入参、条件、排序与返回列一律用字段短键，且限在该查询操作声明的可读字段范围内。
/// </para>
/// </summary>
internal static class McpRecordTools
{
    /// <summary>
    /// raw 表达式中的字段短键引用形式：<c>${短键}</c>。
    /// </summary>
    private static readonly Regex RawVariablePattern = new Regex(@"\$\{([A-Za-z0-9_]+)\}", RegexOptions.Compiled);

    /// <summary>
    /// 按条件查询记录列表：返回记录数组、总条数与分页信息。
    /// <para>
    /// <c>entity_name</c> 为表单/实体短键；<c>operation</c> 为查询操作短键，省略时取该表上的默认查询操作；
    /// <c>filter</c> 为结构化条件（契约见 <see cref="StructuredQueryConditionConverter"/>，支持 and/or/not 与 raw）；
    /// <c>sort</c> 为结构化排序；<c>fields</c> 为要返回的字段短键，省略时返回该操作的全部可读字段；
    /// <c>page</c>/<c>page_size</c> 为分页（页码从 1 起）。
    /// </para>
    /// <para>
    /// 对外只出现短键：条件、排序与返回列里的字段标识只认字段短键，且必须落在该查询操作声明的可读字段范围内，
    /// 越界或未知一律报错，不暴露真实表名与列名。
    /// </para>
    /// </summary>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果。</returns>
    internal static object QueryRecords(IDictionary<string, object> arguments)
    {
        string entityRef = ReadText(arguments, ArgumentEntityName);
        if (string.IsNullOrWhiteSpace(entityRef))
        {
            return TextResult("缺少参数 entity_name：请提供表单/实体短键（list_entities 返回的 name）。", true);
        }

        int page = ReadInt(arguments, ArgumentPage, 1, 1, Int32.MaxValue, out string pageError);
        if (pageError != null)
        {
            return TextResult(pageError, true);
        }

        int pageSize = ReadInt(arguments, ArgumentPageSize, DefaultPageSize, 1, MaxPageSize, out string pageSizeError);
        if (pageSizeError != null)
        {
            return TextResult(pageSizeError, true);
        }

        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            RecordScope scope;
            string error = OpenRecordScope(runningContext, entityRef, ReadText(arguments, ArgumentOperation), out scope);
            if (error != null)
            {
                return TextResult(error, true);
            }

            try
            {
                Expression condition = ToRecordCondition(runningContext, scope, arguments);
                error = CheckExpressionReadable(scope, condition, ArgumentFilter);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                OrderCollection orders = ToRecordOrders(scope, arguments);
                error = CheckOrdersReadable(scope, orders, ArgumentSort);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                List<EntityField> outputFields;
                error = ResolveOutputFields(scope, arguments, out outputFields);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(scope.Bentity.EntityName, false);
                criteria.Add(condition, true);
                scope.Operation.ProcessCriteria(runningContext, Principal.Current, criteria, false);
                if (orders != null && orders.Count > 0)
                {
                    criteria.AddOrder(orders);
                }

                PagingInfo pagingInfo = new PagingInfo(pageSize, page - 1);
                List<Edata> records = Inquiry.List(criteria, ref pagingInfo);

                string json = WriteJson(writer =>
                {
                    writer.WriteStartObject();
                    WriteRecordScopeProperties(writer, scope);
                    writer.WriteNumber(ArgumentPage, page);
                    writer.WriteNumber(ArgumentPageSize, pageSize);
                    writer.WriteNumber("totalCount", pagingInfo.ItemCount);
                    writer.WriteNumber("pageCount", pagingInfo.Count);
                    writer.WriteNumber("count", records.Count);
                    WriteFieldKeys(writer, ArgumentFields, outputFields);
                    writer.WritePropertyName("records");
                    writer.WriteStartArray();
                    foreach (Edata record in records)
                    {
                        WriteRecord(runningContext, writer, record, outputFields);
                    }

                    writer.WriteEndArray();
                    writer.WriteEndObject();
                });

                return TextResult(json);
            }
            catch (StructuredConditionException ex)
            {
                return TextResult(ex.Message, true);
            }
            catch (Exception ex)
            {
                return TextResult("查询失败：" + ex.Message, true);
            }
        }
    }

    /// <summary>
    /// 获取单条记录详情：<c>record_id</c> 为记录主键（query_records 返回记录中的主键字段值）。
    /// <para>
    /// 权限与字段范围同 <see cref="QueryRecords"/>：先校验查询操作权限，再校验记录落在操作的数据范围内，
    /// 输出只含该操作可读的字段（一律短键）。
    /// </para>
    /// </summary>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果。</returns>
    internal static object GetRecord(IDictionary<string, object> arguments)
    {
        string entityRef = ReadText(arguments, ArgumentEntityName);
        if (string.IsNullOrWhiteSpace(entityRef))
        {
            return TextResult("缺少参数 entity_name：请提供表单/实体短键（list_entities 返回的 name）。", true);
        }

        string recordRef = ReadText(arguments, ArgumentRecordId);
        if (string.IsNullOrWhiteSpace(recordRef))
        {
            return TextResult("缺少参数 record_id：请提供记录主键。", true);
        }

        recordRef = recordRef.Trim();
        Comb recordId;
        if (!Comb.TryParse(recordRef, out recordId) || recordId.IsEmpty)
        {
            return TextResult("参数 record_id 不是合法的记录主键。", true);
        }

        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            RecordScope scope;
            string error = OpenRecordScope(runningContext, entityRef, ReadText(arguments, ArgumentOperation), out scope);
            if (error != null)
            {
                return TextResult(error, true);
            }

            try
            {
                List<EntityField> outputFields;
                error = ResolveOutputFields(scope, arguments, out outputFields);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                Edata record = Inquiry.Get(runningContext, scope.Bentity.EntityName, recordId);
                if (record == null)
                {
                    return TextResult("记录不存在或不可读取：" + entityRef + " / " + recordRef, true);
                }

                if (!scope.Operation.CheckDataRange(runningContext, Principal.Current, record, true))
                {
                    return TextResult("该记录超出当前查询操作的数据范围：" + entityRef + " / " + recordRef, true);
                }

                string json = WriteJson(writer =>
                {
                    writer.WriteStartObject();
                    WriteRecordScopeProperties(writer, scope);
                    WriteFieldKeys(writer, ArgumentFields, outputFields);
                    writer.WritePropertyName("record");
                    WriteRecord(runningContext, writer, record, outputFields);
                    writer.WriteEndObject();
                });

                return TextResult(json);
            }
            catch (StructuredConditionException ex)
            {
                return TextResult(ex.Message, true);
            }
            catch (Exception ex)
            {
                return TextResult("查询失败：" + ex.Message, true);
            }
        }
    }

    /// <summary>
    /// 执行简单聚合：按 <c>metrics</c> 对满足 <c>filter</c> 的记录计算 sum/avg/min/max/count，可用 <c>group_by</c> 分组。
    /// <para>
    /// <c>metrics</c> 形如 <c>[{"field":"字段短键","op":"sum|avg|min|max"},{"op":"count"}]</c>（count 不需 field，省略 metrics 时默认 count）；
    /// <c>group_by</c> 为分组字段短键或其数组，省略时不分组（单行结果）。
    /// 字段标识与 <see cref="QueryRecords"/> 同规：只认短键且必须在查询操作的可读字段范围内。
    /// </para>
    /// </summary>
    /// <param name="arguments">工具入参。</param>
    /// <returns>工具结果。</returns>
    internal static object AggregateRecords(IDictionary<string, object> arguments)
    {
        string entityRef = ReadText(arguments, ArgumentEntityName);
        if (string.IsNullOrWhiteSpace(entityRef))
        {
            return TextResult("缺少参数 entity_name：请提供表单/实体短键（list_entities 返回的 name）。", true);
        }

        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            RecordScope scope;
            string error = OpenRecordScope(runningContext, entityRef, ReadText(arguments, ArgumentOperation), out scope);
            if (error != null)
            {
                return TextResult(error, true);
            }

            try
            {
                Expression condition = ToRecordCondition(runningContext, scope, arguments);
                error = CheckExpressionReadable(scope, condition, ArgumentFilter);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                List<EntityField> groupFields;
                error = ResolveGroupByFields(scope, arguments, out groupFields);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                List<RecordMetric> metrics;
                error = ResolveMetrics(scope, arguments, out metrics);
                if (error != null)
                {
                    return TextResult(error, true);
                }

                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(scope.Bentity.EntityName, false);
                criteria.Add(condition, true);
                scope.Operation.ProcessCriteria(runningContext, Principal.Current, criteria, false);

                return groupFields.Count == 0
                    ? AggregateWithoutGroupBy(runningContext, scope, criteria, metrics)
                    : AggregateWithGroupBy(runningContext, scope, criteria, groupFields, metrics);
            }
            catch (StructuredConditionException ex)
            {
                return TextResult(ex.Message, true);
            }
            catch (Exception ex)
            {
                return TextResult("聚合失败：" + ex.Message, true);
            }
        }
    }

    /// <summary>
    /// 不分组聚合：单行结果，记录数取条件命中的记录总数，其余指标各执行一次聚合查询。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="criteria">查询条件（已应用权限与过滤条件）。</param>
    /// <param name="metrics">聚合指标。</param>
    /// <returns>工具结果。</returns>
    private static object AggregateWithoutGroupBy(IRunningContext runningContext, RecordScope scope, ICriteria criteria, List<RecordMetric> metrics)
    {
        int totalCount = criteria.GetRecordCount();
        List<string> metricNames = new List<string>(metrics.Count);
        Dictionary<string, object> values = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (RecordMetric metric in metrics)
        {
            metricNames.Add(metric.Name);
            values[metric.Name] = metric.Count ? (object) totalCount : EvaluateMetric(criteria, metric);
        }

        string json = WriteJson(writer =>
        {
            writer.WriteStartObject();
            WriteRecordScopeProperties(writer, scope);
            WriteFieldKeys(writer, ArgumentGroupBy, new List<EntityField>());
            WriteNames(writer, ArgumentMetrics, metricNames);
            writer.WriteNumber("totalCount", totalCount);
            writer.WriteNumber("count", 1);
            writer.WritePropertyName("groups");
            writer.WriteStartArray();
            writer.WriteStartObject();
            foreach (RecordMetric metric in metrics)
            {
                WriteValue(runningContext, writer, metric.Name, values[metric.Name]);
            }

            writer.WriteEndObject();
            writer.WriteEndArray();
            writer.WriteEndObject();
        });

        return TextResult(json);
    }

    /// <summary>
    /// 分组聚合：按分组字段分组后逐组计算指标，结果行数受 <see cref="McpServer.MaxAggregateGroups"/> 限制（超出时标注 truncated）。
    /// <para>
    /// 分组列与指标列都通过 select 产出，按自动生成的别名从 <see cref="SimpleTable"/> 取值；
    /// 与平台分组报表（<c>GroupByInquirer</c>）一致，分组查询会为分组列附加升序排序，避免无排序时分页/限行出错。
    /// </para>
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="criteria">查询条件（已应用权限与过滤条件）。</param>
    /// <param name="groupFields">分组字段。</param>
    /// <param name="metrics">聚合指标。</param>
    /// <returns>工具结果。</returns>
    private static object AggregateWithGroupBy(IRunningContext runningContext, RecordScope scope, ICriteria criteria, List<EntityField> groupFields, List<RecordMetric> metrics)
    {
        List<string> groupAliases = new List<string>(groupFields.Count);
        foreach (EntityField field in groupFields)
        {
            string alias = criteria.GenerateSelectAlias();
            criteria.AddGroupBy(new VariableExpression(field.Name), alias);
            criteria.AddOrder(Order.Asc(new VariableExpression(field.Name)));
            groupAliases.Add(alias);
        }

        List<string> metricAliases = new List<string>(metrics.Count);
        List<string> metricNames = new List<string>(metrics.Count);
        foreach (RecordMetric metric in metrics)
        {
            string alias = criteria.GenerateSelectAlias();
            criteria.AddSelect(metric.CreateExpression(), alias);
            metricAliases.Add(alias);
            metricNames.Add(metric.Name);
        }

        // 多取一行用于判断是否被截断
        criteria.SetMaxResults(MaxAggregateGroups + 1);
        SimpleTable table = criteria.GetSimpleTable();

        List<SimpleTableRow> rows = new List<SimpleTableRow>(table.Rows);
        bool truncated = rows.Count > MaxAggregateGroups;
        if (truncated)
        {
            rows.RemoveAt(rows.Count - 1);
        }

        string json = WriteJson(writer =>
        {
            writer.WriteStartObject();
            WriteRecordScopeProperties(writer, scope);
            WriteFieldKeys(writer, ArgumentGroupBy, groupFields);
            WriteNames(writer, ArgumentMetrics, metricNames);
            writer.WriteNumber("count", rows.Count);
            if (truncated)
            {
                writer.WriteBoolean("truncated", true);
            }

            writer.WritePropertyName("groups");
            writer.WriteStartArray();
            foreach (SimpleTableRow row in rows)
            {
                writer.WriteStartObject();
                for (int i = 0; i < groupFields.Count; i++)
                {
                    WriteValue(runningContext, writer, groupFields[i].ShortKey, row[groupAliases[i]]);
                }

                for (int i = 0; i < metrics.Count; i++)
                {
                    WriteValue(runningContext, writer, metrics[i].Name, row[metricAliases[i]]);
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        });

        return TextResult(json);
    }

    /// <summary>
    /// 递归改写结构化条件里 raw 节点的表达式文本：把字段短键引用（<c>${短键}</c>）换成真实字段名。
    /// <para>
    /// raw 是平台表达式原文，表达式语法里的变量是真实字段名；MCP 对外只暴露短键，因此调用方写的是短键，
    /// 这里在交给表达式解析器之前完成替换（只认短键，短键未知即报错）。
    /// </para>
    /// </summary>
    /// <param name="entity">条件所属实体。</param>
    /// <param name="node">结构化条件节点（条件对象或条件数组）。</param>
    private static void RewriteRawShortKeys(Entity entity, JsonNode node)
    {
        if (node is JsonArray array)
        {
            foreach (JsonNode item in array)
            {
                RewriteRawShortKeys(entity, item);
            }

            return;
        }

        JsonObject jsonObject = node as JsonObject;
        if (jsonObject == null)
        {
            return;
        }

        string op;
        if (jsonObject.TryGetValue<string>(StructuredQueryCondition.KEY_OP, out op)
            && string.Equals(StructuredQueryCondition.NormalizeOp(op), StructuredQueryCondition.OP_RAW, StringComparison.OrdinalIgnoreCase))
        {
            string expression;
            if (jsonObject.TryGetValue<string>(StructuredQueryCondition.KEY_EXPRESSION, out expression) && !string.IsNullOrEmpty(expression))
            {
                jsonObject.Set(StructuredQueryCondition.KEY_EXPRESSION, new JsonValue(RewriteRawExpression(entity, expression)));
            }

            return;
        }

        JsonArray conditions;
        if (jsonObject.TryGet<JsonArray>(StructuredQueryCondition.KEY_CONDITIONS, out conditions) && conditions != null)
        {
            foreach (JsonNode child in conditions)
            {
                RewriteRawShortKeys(entity, child);
            }
        }
    }

    /// <summary>
    /// 把 raw 表达式里的字段短键引用替换为真实字段名。
    /// </summary>
    /// <param name="entity">表达式所属实体。</param>
    /// <param name="expression">raw 表达式文本。</param>
    /// <returns>替换后的表达式文本。</returns>
    /// <remarks>只替换 <c>${…}</c> 形式的变量引用（裸标识符在表达式语法里是函数名，不参与替换）；短键未知时抛出 <see cref="StructuredConditionException"/>。</remarks>
    internal static string RewriteRawExpression(Entity entity, string expression)
    {
        if (string.IsNullOrEmpty(expression))
        {
            return expression;
        }

        return RawVariablePattern.Replace(expression, match =>
        {
            string shortKey = match.Groups[1].Value;
            EntityField field = FindFieldByShortKey(entity, shortKey);
            if (field == null)
            {
                throw new StructuredConditionException($"未知字段短键 {shortKey}。当前实体的可用字段（短键）：{DescribeShortKeys(entity)}。");
            }

            return VariableExpression.PREFIX + field.Name + VariableExpression.SUFFIX;
        });
    }

    /// <summary>
    /// 解析 filter 参数为平台表达式（无 filter 时返回空）。
    /// </summary>
    /// <param name="runningContext">运行上下文（raw 条件需要表达式解析器）。</param>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="arguments">工具入参。</param>
    /// <returns>平台表达式；无过滤条件时返回 null。</returns>
    private static Expression ToRecordCondition(IRunningContext runningContext, RecordScope scope, IDictionary<string, object> arguments)
    {
        if (arguments == null || !arguments.ContainsKey(ArgumentFilter))
        {
            return null;
        }

        JsonNode filter = ToJsonNode(arguments[ArgumentFilter]);
        if (filter == null)
        {
            return null;
        }

        RewriteRawShortKeys(scope.Bentity.Entity, filter);
        return StructuredQueryConditionConverter.ToCondition(runningContext.Kernel, scope.Bentity.Entity, filter);
    }

    /// <summary>
    /// 解析 sort 参数为平台排序集合（无 sort 时返回空）。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="arguments">工具入参。</param>
    /// <returns>平台排序集合；无排序时返回 null。</returns>
    private static OrderCollection ToRecordOrders(RecordScope scope, IDictionary<string, object> arguments)
    {
        if (arguments == null || !arguments.ContainsKey(ArgumentSort))
        {
            return null;
        }

        JsonNode sort = ToJsonNode(arguments[ArgumentSort]);
        if (sort == null)
        {
            return null;
        }

        return StructuredQueryConditionConverter.ToOrders(scope.Bentity.Entity, sort);
    }

    /// <summary>
    /// 把 MCP 传输层展开的 CLR 结构还原为 JSON 节点树。
    /// <para>
    /// 传输层把 <c>params.arguments</c> 展开成 CLR 原语与容器：对象为 <see cref="Dictionary{TKey, TValue}"/>、
    /// 数组为 <see cref="List{T}"/>、数字为 long/double、布尔为 bool、null 为 null（见 <c>Ea.Web.Mcp.McpController</c>），
    /// 而结构化条件转换器要的是 <see cref="JsonNode"/>，故在此还原。
    /// </para>
    /// </summary>
    /// <param name="value">CLR 值。</param>
    /// <returns>JSON 节点；入参为空时返回 null。</returns>
    private static JsonNode ToJsonNode(object value)
    {
        if (value == null)
        {
            return null;
        }

        IDictionary<string, object> map = value as IDictionary<string, object>;
        if (map != null)
        {
            JsonObject jsonObject = new JsonObject();
            foreach (KeyValuePair<string, object> pair in map)
            {
                jsonObject.Set(pair.Key, NullSafeJsonNode(pair.Value));
            }

            return jsonObject;
        }

        IDictionary dictionary = value as IDictionary;
        if (dictionary != null)
        {
            JsonObject jsonObject = new JsonObject();
            foreach (DictionaryEntry entry in dictionary)
            {
                jsonObject.Set(Convert.ToString(entry.Key, CultureInfo.InvariantCulture), NullSafeJsonNode(entry.Value));
            }

            return jsonObject;
        }

        if (value is string)
        {
            return new JsonValue(value);
        }

        IEnumerable enumerable = value as IEnumerable;
        if (enumerable != null)
        {
            JsonArray array = new JsonArray();
            foreach (object item in enumerable)
            {
                array.Add(NullSafeJsonNode(item));
            }

            return array;
        }

        return new JsonValue(value);
    }

    /// <summary>
    /// 还原单个 JSON 节点，空值还原为 JSON null（结构化条件的 value 不允许为空，由转换器报错）。
    /// </summary>
    /// <param name="value">CLR 值。</param>
    /// <returns>JSON 节点。</returns>
    private static JsonNode NullSafeJsonNode(object value)
    {
        return ToJsonNode(value) ?? new JsonValue((object) null);
    }

    /// <summary>
    /// 打开记录类工具的上下文：解析表单/实体短键与查询操作短键（省略时取默认查询操作），并算出该操作的可读字段范围。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="entityRef">表单/实体短键。</param>
    /// <param name="operationRef">查询操作短键（可为空）。</param>
    /// <param name="scope">上下文。</param>
    /// <returns>成功返回 null；否则返回错误说明。</returns>
    private static string OpenRecordScope(IRunningContext runningContext, string entityRef, string operationRef, out RecordScope scope)
    {
        scope = null;

        entityRef = entityRef.Trim();
        IEntityService entityService = runningContext.Service<IEntityService>();
        if (!entityService.ContainsShortKey(entityRef))
        {
            return "未知的表单/实体：" + entityRef;
        }

        Bentity bentity;
        if (!runningContext.Service<IBentityService>().TryGet(entityService.GetByShortKey(entityRef).Name, out bentity) || bentity == null)
        {
            return "未知的表单/实体：" + entityRef;
        }

        QueryOperation operation;
        if (string.IsNullOrWhiteSpace(operationRef))
        {
            operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, bentity.EntityName);
            if (operation == null)
            {
                return "该表单/实体没有可用的默认查询操作：" + entityRef;
            }

            if (!operation.Check(runningContext, true))
            {
                return "当前身份不可查询该表单/实体（没有通过权限校验的查询操作）：" + entityRef;
            }
        }
        else
        {
            string operationKey = operationRef.Trim();
            operation = null;
            foreach (QueryOperation candidate in McpMetadataTools.GetAccessibleQueryOperations(runningContext, bentity.EntityName))
            {
                if (string.Equals(candidate.ShortKey, operationKey, StringComparison.Ordinal))
                {
                    operation = candidate;
                    break;
                }
            }

            if (operation == null)
            {
                return "未知或无权使用的查询操作：" + operationKey + "。可用查询操作见 get_entity_schema 的 queryOperations（name 为查询操作短键）。";
            }
        }

        scope = new RecordScope
        {
            Bentity = bentity,
            Operation = operation,
            ReadableFields = GetReadableFields(bentity, operation),
        };
        return null;
    }

    /// <summary>
    /// 取查询操作声明的可读字段：包含全部时按表字段全集展开并剔除排除项，否则取包含清单。
    /// </summary>
    /// <param name="bentity">表单/实体。</param>
    /// <param name="operation">查询操作。</param>
    /// <returns>可读字段集合。</returns>
    private static List<EntityField> GetReadableFields(Bentity bentity, QueryOperation operation)
    {
        List<EntityField> result = new List<EntityField>();
        var readables = operation.Readables.Fields;
        if (readables.IsIncludeAll)
        {
            foreach (EntityField field in bentity.Entity.Fields)
            {
                if (readables.Excludes != null && System.Linq.Enumerable.Contains(readables.Excludes, field.Name))
                {
                    continue;
                }

                result.Add(field);
            }

            return result;
        }

        if (readables.Includes != null)
        {
            foreach (string name in readables.Includes)
            {
                EntityField field;
                if (bentity.Entity.Fields.TryGet(name, out field))
                {
                    result.Add(field);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 解析 fields 参数为要输出的字段（省略时输出全部可读字段）。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="arguments">工具入参。</param>
    /// <param name="fields">输出字段。</param>
    /// <returns>成功返回 null；否则返回错误说明。</returns>
    private static string ResolveOutputFields(RecordScope scope, IDictionary<string, object> arguments, out List<EntityField> fields)
    {
        fields = scope.ReadableFields;
        if (arguments == null || !arguments.ContainsKey(ArgumentFields))
        {
            return null;
        }

        List<string> shortKeys = ReadTextList(arguments[ArgumentFields]);
        if (shortKeys == null || shortKeys.Count == 0)
        {
            return "参数 " + ArgumentFields + " 必须是字段短键或其数组。";
        }

        List<EntityField> result = new List<EntityField>();
        foreach (string shortKey in shortKeys)
        {
            EntityField field;
            string error = ResolveReadableField(scope, shortKey, ArgumentFields, out field);
            if (error != null)
            {
                return error;
            }

            if (!result.Contains(field))
            {
                result.Add(field);
            }
        }

        fields = result;
        return null;
    }

    /// <summary>
    /// 解析 group_by 参数为分组字段（省略或为空时不分组）。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="arguments">工具入参。</param>
    /// <param name="groupFields">分组字段。</param>
    /// <returns>成功返回 null；否则返回错误说明。</returns>
    private static string ResolveGroupByFields(RecordScope scope, IDictionary<string, object> arguments, out List<EntityField> groupFields)
    {
        groupFields = new List<EntityField>();
        if (arguments == null || !arguments.ContainsKey(ArgumentGroupBy))
        {
            return null;
        }

        List<string> shortKeys = ReadTextList(arguments[ArgumentGroupBy]);
        if (shortKeys == null || shortKeys.Count == 0)
        {
            return "参数 " + ArgumentGroupBy + " 必须是字段短键或其数组。";
        }

        foreach (string shortKey in shortKeys)
        {
            EntityField field;
            string error = ResolveReadableField(scope, shortKey, ArgumentGroupBy, out field);
            if (error != null)
            {
                return error;
            }

            if (!groupFields.Contains(field))
            {
                groupFields.Add(field);
            }
        }

        return null;
    }

    /// <summary>
    /// 解析 metrics 参数为聚合指标（省略时默认 count）。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="arguments">工具入参。</param>
    /// <param name="metrics">聚合指标。</param>
    /// <returns>成功返回 null；否则返回错误说明。</returns>
    private static string ResolveMetrics(RecordScope scope, IDictionary<string, object> arguments, out List<RecordMetric> metrics)
    {
        metrics = new List<RecordMetric>();

        object raw;
        if (arguments == null || !arguments.TryGetValue(ArgumentMetrics, out raw) || raw == null)
        {
            metrics.Add(new RecordMetric(MetricCount, null));
            return null;
        }

        IEnumerable items = raw as IEnumerable;
        if (items == null || raw is string)
        {
            return "参数 " + ArgumentMetrics + " 必须是 [{\"field\":\"字段短键\",\"op\":\"sum|avg|min|max\"}] 形式的数组（count 可不带 field）。";
        }

        HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
        foreach (object item in items)
        {
            IDictionary<string, object> metricArguments = item as IDictionary<string, object>;
            if (metricArguments == null)
            {
                return "参数 " + ArgumentMetrics + " 的每一项都必须是对象。";
            }

            string op = ReadText(metricArguments, "op");
            if (string.IsNullOrWhiteSpace(op))
            {
                return "参数 " + ArgumentMetrics + " 的每一项都必须提供 op（sum、avg、min、max、count）。";
            }

            string normalized = NormalizeMetricOp(op);
            if (normalized == null)
            {
                return "参数 " + ArgumentMetrics + " 不支持的操作 " + op + "。可选：sum、avg、min、max、count。";
            }

            RecordMetric metric;
            if (normalized == MetricCount)
            {
                metric = new RecordMetric(MetricCount, null);
            }
            else
            {
                EntityField field;
                string error = ResolveReadableField(scope, ReadText(metricArguments, "field"), ArgumentMetrics, out field);
                if (error != null)
                {
                    return error;
                }

                metric = new RecordMetric(normalized, field);
            }

            if (!names.Add(metric.Name))
            {
                return "参数 " + ArgumentMetrics + " 中的 " + metric.Name + " 重复，请合并同名指标。";
            }

            metrics.Add(metric);
        }

        if (metrics.Count == 0)
        {
            metrics.Add(new RecordMetric(MetricCount, null));
        }

        return null;
    }

    /// <summary>
    /// 归一聚合操作名（接受 average 别名），不支持时返回 null。
    /// </summary>
    /// <param name="op">操作名。</param>
    /// <returns>规范操作名。</returns>
    private static string NormalizeMetricOp(string op)
    {
        switch (op.Trim().ToLowerInvariant())
        {
            case MetricSum:
                return MetricSum;

            case "average":
            case MetricAverage:
                return MetricAverage;

            case MetricMin:
                return MetricMin;

            case MetricMax:
                return MetricMax;

            case MetricCount:
                return MetricCount;

            default:
                return null;
        }
    }

    /// <summary>
    /// 执行一个非计数指标（sum/avg/min/max）。
    /// </summary>
    /// <param name="criteria">查询条件（已应用权限与过滤条件）。</param>
    /// <param name="metric">聚合指标。</param>
    /// <returns>聚合结果。</returns>
    private static object EvaluateMetric(ICriteria criteria, RecordMetric metric)
    {
        switch (metric.Op)
        {
            case MetricSum:
                return criteria.Converging.Sum(metric.Field.Name);

            case MetricAverage:
                return criteria.Converging.Average(metric.Field.Name);

            case MetricMin:
                return criteria.Converging.Min(metric.Field.Name);

            case MetricMax:
                return criteria.Converging.Max(metric.Field.Name);

            default:
                return null;
        }
    }

    /// <summary>
    /// 按字段短键解析字段，并校验它落在查询操作的可读字段范围内。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="shortKey">字段短键。</param>
    /// <param name="usage">参数名（用于错误提示）。</param>
    /// <param name="field">解析到的字段。</param>
    /// <returns>成功返回 null；否则返回错误说明。</returns>
    private static string ResolveReadableField(RecordScope scope, string shortKey, string usage, out EntityField field)
    {
        field = null;
        if (string.IsNullOrWhiteSpace(shortKey))
        {
            return "参数 " + usage + " 不能包含空的字段短键。";
        }

        try
        {
            field = StructuredQueryConditionConverter.ResolveFieldByShortKey(scope.Bentity.Entity, shortKey.Trim());
        }
        catch (StructuredConditionException ex)
        {
            return ex.Message;
        }

        foreach (EntityField readable in scope.ReadableFields)
        {
            if (string.Equals(readable.Name, field.Name, StringComparison.Ordinal))
            {
                return null;
            }
        }

        return "字段 " + field.ShortKey + " 不在本次查询允许读取的字段范围内（" + usage + "）。可用字段见 get_entity_schema 的 queryOperations 的 readableFields。";
    }

    /// <summary>
    /// 校验表达式引用的字段都可读：不允许带数据源/关联前缀的引用，也不允许越出查询操作的可读字段范围。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="expression">平台表达式。</param>
    /// <param name="usage">参数名（用于错误提示）。</param>
    /// <returns>通过返回 null；否则返回错误说明（错误文本不出现真实列名）。</returns>
    private static string CheckExpressionReadable(RecordScope scope, Expression expression, string usage)
    {
        if (Expression.IsNullOrEmpty(expression))
        {
            return null;
        }

        string error = null;
        VariableExpression.ForEach(expression, variable =>
        {
            VariableName variableName = variable.VariableName;
            if (!string.IsNullOrEmpty(variableName.SourcePrefix) || !string.IsNullOrEmpty(variableName.JoinPrefix))
            {
                error = "参数 " + usage + " 不支持关联字段或带数据源前缀的引用。";
                return false;
            }

            EntityField field = FindFieldByName(scope.Bentity.Entity, variableName.FieldName);
            if (field == null)
            {
                error = "参数 " + usage + " 引用了未知字段。";
                return false;
            }

            foreach (EntityField readable in scope.ReadableFields)
            {
                if (string.Equals(readable.Name, field.Name, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            error = "字段 " + field.ShortKey + " 不在本次查询允许读取的字段范围内（" + usage + "）。可用字段见 get_entity_schema 的 queryOperations 的 readableFields。";
            return false;
        });

        return error;
    }

    /// <summary>
    /// 校验排序引用的字段都可读（规则同 <see cref="CheckExpressionReadable"/>）。
    /// </summary>
    /// <param name="scope">记录查询上下文。</param>
    /// <param name="orders">平台排序集合。</param>
    /// <param name="usage">参数名（用于错误提示）。</param>
    /// <returns>通过返回 null；否则返回错误说明。</returns>
    private static string CheckOrdersReadable(RecordScope scope, OrderCollection orders, string usage)
    {
        if (orders == null)
        {
            return null;
        }

        foreach (Order order in orders)
        {
            string error = CheckExpressionReadable(scope, order.Expression, usage);
            if (error != null)
            {
                return error;
            }
        }

        return null;
    }

    /// <summary>
    /// 按短键查字段（只认短键）。
    /// </summary>
    /// <param name="entity">实体。</param>
    /// <param name="shortKey">字段短键。</param>
    /// <returns>字段；不存在时返回 null。</returns>
    private static EntityField FindFieldByShortKey(Entity entity, string shortKey)
    {
        if (entity == null || entity.Fields == null || string.IsNullOrEmpty(shortKey))
        {
            return null;
        }

        foreach (EntityField field in entity.Fields)
        {
            if (!string.IsNullOrEmpty(field.ShortKey) && string.Equals(field.ShortKey, shortKey, StringComparison.Ordinal))
            {
                return field;
            }
        }

        return null;
    }

    /// <summary>
    /// 按真实列名查字段。
    /// </summary>
    /// <param name="entity">实体。</param>
    /// <param name="fieldName">字段名（真实列名）。</param>
    /// <returns>字段；不存在时返回 null。</returns>
    private static EntityField FindFieldByName(Entity entity, string fieldName)
    {
        if (entity == null || entity.Fields == null || string.IsNullOrEmpty(fieldName))
        {
            return null;
        }

        EntityField field;
        return entity.Fields.TryGet(fieldName, out field) ? field : null;
    }

    /// <summary>
    /// 列出实体的可用字段短键（用于错误提示，最多 30 个，不出现真实字段名）。
    /// </summary>
    /// <param name="entity">实体。</param>
    /// <returns>短键清单。</returns>
    private static string DescribeShortKeys(Entity entity)
    {
        if (entity == null || entity.Fields == null || entity.Fields.Count == 0)
        {
            return "（无）";
        }

        const int MAX = 30;
        StringBuilder builder = new StringBuilder();
        int count = 0;
        foreach (EntityField field in entity.Fields)
        {
            if (string.IsNullOrEmpty(field.ShortKey))
            {
                continue;
            }

            if (count >= MAX)
            {
                builder.Append("…");
                break;
            }

            if (count > 0)
            {
                builder.Append("、");
            }

            builder.Append(field.ShortKey);
            count++;
        }

        return count == 0 ? "（无）" : builder.ToString();
    }

    /// <summary>
    /// 把参数值读成字符串列表（接受单值或数组）。
    /// </summary>
    /// <param name="value">参数值。</param>
    /// <returns>字符串列表；无法解析时返回 null。</returns>
    private static List<string> ReadTextList(object value)
    {
        if (value == null)
        {
            return null;
        }

        if (value is string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : new List<string> { text.Trim() };
        }

        IEnumerable enumerable = value as IEnumerable;
        if (enumerable == null)
        {
            return null;
        }

        List<string> result = new List<string>();
        foreach (object item in enumerable)
        {
            string itemText = Convert.ToString(item, CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(itemText))
            {
                result.Add(itemText.Trim());
            }
        }

        return result;
    }

    /// <summary>
    /// 读取整数型工具参数（缺省时取默认值）。
    /// </summary>
    /// <param name="arguments">工具入参。</param>
    /// <param name="key">参数名。</param>
    /// <param name="defaultValue">缺省值。</param>
    /// <param name="min">允许的最小值。</param>
    /// <param name="max">允许的最大值。</param>
    /// <param name="error">参数非法时的说明。</param>
    /// <returns>参数值。</returns>
    private static int ReadInt(IDictionary<string, object> arguments, string key, int defaultValue, int min, int max, out string error)
    {
        error = null;
        object value;
        if (arguments == null || !arguments.TryGetValue(key, out value) || value == null)
        {
            return defaultValue;
        }

        int result;
        decimal number;
        try
        {
            number = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }
        catch (Exception)
        {
            error = "参数 " + key + " 必须是整数。";
            return defaultValue;
        }

        if (number != Math.Truncate(number) || number < Int32.MinValue || number > Int32.MaxValue)
        {
            error = "参数 " + key + " 必须是整数。";
            return defaultValue;
        }

        result = (int) number;
        if (result < min || result > max)
        {
            error = "参数 " + key + " 必须在 " + min + " 到 " + max + " 之间（当前 " + result + "）。";
        }

        return result;
    }

    /// <summary>
    /// 写记录类工具的公共属性：实体短键与查询操作短键。
    /// </summary>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="scope">记录查询上下文。</param>
    private static void WriteRecordScopeProperties(Utf8JsonWriter writer, RecordScope scope)
    {
        writer.WriteString("entity", scope.Bentity.Entity.ShortKey);
        writer.WriteString(ArgumentOperation, scope.Operation.ShortKey);
    }

    /// <summary>
    /// 写字段短键数组。
    /// </summary>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="name">属性名。</param>
    /// <param name="fields">字段集合。</param>
    private static void WriteFieldKeys(Utf8JsonWriter writer, string name, IEnumerable<EntityField> fields)
    {
        writer.WritePropertyName(name);
        writer.WriteStartArray();
        foreach (EntityField field in fields)
        {
            writer.WriteStringValue(field.ShortKey);
        }

        writer.WriteEndArray();
    }

    /// <summary>
    /// 写字符串数组。
    /// </summary>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="name">属性名。</param>
    /// <param name="values">取值集合。</param>
    private static void WriteNames(Utf8JsonWriter writer, string name, IEnumerable<string> values)
    {
        writer.WritePropertyName(name);
        writer.WriteStartArray();
        foreach (string value in values)
        {
            writer.WriteStringValue(value);
        }

        writer.WriteEndArray();
    }

    /// <summary>
    /// 写一条记录：只写给定的字段，键为字段短键。
    /// </summary>
    /// <param name="runningContext">运行上下文（用于值的文本化）。</param>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="data">记录。</param>
    /// <param name="fields">要输出的字段。</param>
    private static void WriteRecord(IRunningContext runningContext, Utf8JsonWriter writer, Edata data, IEnumerable<EntityField> fields)
    {
        writer.WriteStartObject();
        foreach (EntityField field in fields)
        {
            WriteValue(runningContext, writer, field.ShortKey, data[field.Name]);
        }

        writer.WriteEndObject();
    }

    /// <summary>
    /// 写一个字段值：空值写 null，布尔写布尔，数值写数字，其余按平台方式序列化为文本（与平台其它 AI 通道口径一致）。
    /// </summary>
    /// <param name="runningContext">运行上下文。</param>
    /// <param name="writer">JSON 写入器。</param>
    /// <param name="name">属性名（字段短键或指标名）。</param>
    /// <param name="value">值。</param>
    private static void WriteValue(IRunningContext runningContext, Utf8JsonWriter writer, string name, object value)
    {
        if (value == null || value == DBNull.Value)
        {
            writer.WriteNull(name);
            return;
        }

        if (value is bool boolean)
        {
            writer.WriteBoolean(name, boolean);
            return;
        }

        if (value is decimal decimalValue)
        {
            writer.WriteNumber(name, decimalValue);
            return;
        }

        if (value is long || value is int || value is short || value is sbyte
            || value is byte || value is uint || value is ulong || value is ushort)
        {
            writer.WriteNumber(name, Convert.ToInt64(value, CultureInfo.InvariantCulture));
            return;
        }

        if (value is double || value is float)
        {
            writer.WriteNumber(name, Convert.ToDouble(value, CultureInfo.InvariantCulture));
            return;
        }

        writer.WriteString(name, runningContext.Kernel.Plain.Serialize(value));
    }

    /// <summary>
    /// 记录类工具的公共上下文：表单/实体、查询操作与该操作的可读字段范围。
    /// </summary>
    private sealed class RecordScope
    {
        /// <summary>查询目标的表单/实体。</summary>
        public Bentity Bentity { get; set; }

        /// <summary>本次查询使用的查询操作（已通过权限校验）。</summary>
        public QueryOperation Operation { get; set; }

        /// <summary>该操作声明可读的字段（按实体字段顺序）。</summary>
        public List<EntityField> ReadableFields { get; set; }
    }

    /// <summary>
    /// 聚合指标：聚合操作（sum/avg/min/max/count）、目标字段与输出名。
    /// </summary>
    private sealed class RecordMetric
    {
        /// <summary>
        /// 构造一个聚合指标。
        /// </summary>
        /// <param name="op">规范化的聚合操作名。</param>
        /// <param name="field">聚合目标字段（count 为 null）。</param>
        public RecordMetric(string op, EntityField field)
        {
            Op = op;
            Field = field;
            Name = field == null ? op : op + "_" + field.ShortKey;
        }

        /// <summary>聚合操作名。</summary>
        public string Op { get; }

        /// <summary>聚合目标字段（count 为空）。</summary>
        public EntityField Field { get; }

        /// <summary>输出名：count 为 count，其余为 <c>op_字段短键</c>。</summary>
        public string Name { get; }

        /// <summary>是否为计数。</summary>
        public bool Count
        {
            get { return Op == MetricCount; }
        }

        /// <summary>
        /// 构造聚合表达式（分组查询时作为 select 列）。
        /// </summary>
        /// <returns>聚合表达式。</returns>
        public Expression CreateExpression()
        {
            if (Op == MetricCount)
            {
                return new CountExpression();
            }

            Expression target = new VariableExpression(Field.Name);
            switch (Op)
            {
                case MetricSum:
                    return new SumExpression(target);

                case MetricAverage:
                    return new AvgExpression(target);

                case MetricMin:
                    return new MinExpression(target);

                default:
                    return new MaxExpression(target);
            }
        }
    }
}
