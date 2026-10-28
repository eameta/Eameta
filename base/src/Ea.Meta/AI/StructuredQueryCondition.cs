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
using System.Collections.Generic;
using Ea.Json;

namespace Ea.AI;

/// <summary>
/// 结构化查询条件的契约定义与结构校验（对 AI 友好的 JSON 形态）。
/// </summary>
/// <remarks>
/// 条件对象有两种形态：
/// 1. 逻辑节点：<c>{"logic":"and|or|not","conditions":[...]}</c>（not 只接受一个子条件）；
/// 2. 叶子节点：<c>{"field":"字段短键","op":"操作符","value":值}</c>，或 raw 节点 <c>{"op":"raw","expression":"表达式文本"}</c>。
/// 顶层还允许直接给出数组，数组内条件默认以 and 连接。
/// 每个条件固定三个键：field、op、value（raw 节点为 op、expression）。
/// field 为实体字段短键（<see cref="EntityField.ShortKey"/>，面向 AI 隐藏真实列名），<b>不兼容实体字段名（<see cref="EntityField.Name"/>）</b>。
/// </remarks>
public sealed class StructuredQueryCondition
{
    /// <summary>
    /// 逻辑键
    /// </summary>
    public const string KEY_LOGIC = "logic";

    /// <summary>
    /// 子条件键
    /// </summary>
    public const string KEY_CONDITIONS = "conditions";

    /// <summary>
    /// 字段键（字段短键，不兼容实体字段名）
    /// </summary>
    public const string KEY_FIELD = "field";

    /// <summary>
    /// 操作符键
    /// </summary>
    public const string KEY_OP = "op";

    /// <summary>
    /// 值键
    /// </summary>
    public const string KEY_VALUE = "value";

    /// <summary>
    /// 表达式文本键（raw 节点）
    /// </summary>
    public const string KEY_EXPRESSION = "expression";

    /// <summary>
    /// 排序方向键
    /// </summary>
    public const string KEY_DIRECTION = "direction";

    /// <summary>
    /// 逻辑：与
    /// </summary>
    public const string LOGIC_AND = "and";

    /// <summary>
    /// 逻辑：或
    /// </summary>
    public const string LOGIC_OR = "or";

    /// <summary>
    /// 逻辑：非
    /// </summary>
    public const string LOGIC_NOT = "not";

    /// <summary>
    /// 操作符：等于
    /// </summary>
    public const string OP_EQ = "eq";

    /// <summary>
    /// 操作符：不等于
    /// </summary>
    public const string OP_NE = "ne";

    /// <summary>
    /// 操作符：大于
    /// </summary>
    public const string OP_GT = "gt";

    /// <summary>
    /// 操作符：大于等于
    /// </summary>
    public const string OP_GE = "ge";

    /// <summary>
    /// 操作符：小于
    /// </summary>
    public const string OP_LT = "lt";

    /// <summary>
    /// 操作符：小于等于
    /// </summary>
    public const string OP_LE = "le";

    /// <summary>
    /// 操作符：在列表中
    /// </summary>
    public const string OP_IN = "in";

    /// <summary>
    /// 操作符：不在列表中
    /// </summary>
    public const string OP_NIN = "nin";

    /// <summary>
    /// 操作符：模糊匹配（值即匹配模式，如 %成都%）
    /// </summary>
    public const string OP_LIKE = "like";

    /// <summary>
    /// 操作符：区间（二元数组）
    /// </summary>
    public const string OP_BETWEEN = "between";

    /// <summary>
    /// 操作符：原始表达式（反向转换时无法结构化者的降级形态）
    /// </summary>
    public const string OP_RAW = "raw";

    /// <summary>
    /// 排序方向：正序
    /// </summary>
    public const string DIRECTION_ASC = "asc";

    /// <summary>
    /// 排序方向：逆序
    /// </summary>
    public const string DIRECTION_DESC = "desc";

    private static readonly Dictionary<string, string> OpSynonyms = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "gte", OP_GE },
        { "lte", OP_LE }
    };

    private static readonly HashSet<string> SupportedOps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        OP_EQ, OP_NE, OP_GT, OP_GE, OP_LT, OP_LE, OP_IN, OP_NIN, OP_LIKE, OP_BETWEEN
    };

    /// <summary>
    /// 逻辑（and/or/not），与 <see cref="Conditions"/> 搭配使用
    /// </summary>
    public string Logic { get; set; }

    /// <summary>
    /// 字段短键（EntityField.ShortKey，面向 AI 隐藏真实列名），不兼容实体字段名（EntityField.Name）
    /// </summary>
    public string Field { get; set; }

    /// <summary>
    /// 操作符（规范化后的取值）
    /// </summary>
    public string Op { get; set; }

    /// <summary>
    /// 值（单值或数组，按操作符而定）
    /// </summary>
    public JsonNode Value { get; set; }

    /// <summary>
    /// 原始表达式文本（仅 raw 节点）
    /// </summary>
    public string Expression { get; set; }

    /// <summary>
    /// 子条件集合（仅逻辑节点）
    /// </summary>
    public List<StructuredQueryCondition> Conditions { get; set; }

    /// <summary>
    /// 是否是逻辑节点
    /// </summary>
    public bool IsLogic
    {
        get { return !string.IsNullOrEmpty(Logic); }
    }

    /// <summary>
    /// 是否是原始表达式节点
    /// </summary>
    public bool IsRaw
    {
        get { return OP_RAW.Equals(Op, StringComparison.OrdinalIgnoreCase); }
    }

    /// <summary>
    /// 解析并校验一个条件对象
    /// </summary>
    /// <param name="node">条件节点（JSON 对象）</param>
    /// <returns></returns>
    public static StructuredQueryCondition Parse(JsonNode node)
    {
        if (!(node is JsonObject jsonObject))
        {
            throw new StructuredConditionException("条件必须是 JSON 对象，形如 {\"field\":...,\"op\":...,\"value\":...} 或 {\"logic\":...}。");
        }

        StructuredQueryCondition condition = new StructuredQueryCondition();

        // 逻辑节点
        if (jsonObject.TryGetValue<string>(KEY_LOGIC, out string logicText) && !string.IsNullOrEmpty(logicText))
        {
            condition.Logic = NormalizeLogic(logicText);
            condition.Conditions = new List<StructuredQueryCondition>();
            if (jsonObject.TryGet<JsonArray>(KEY_CONDITIONS, out JsonArray conditionsNode) && conditionsNode != null)
            {
                foreach (JsonNode child in conditionsNode)
                {
                    condition.Conditions.Add(Parse(child));
                }
            }

            if (condition.Conditions.Count == 0)
            {
                throw new StructuredConditionException($"逻辑 {condition.Logic} 的条件必须提供非空的 conditions 数组。");
            }

            if (condition.Logic == LOGIC_NOT && condition.Conditions.Count != 1)
            {
                throw new StructuredConditionException("逻辑 not 只接受恰好一个子条件。");
            }

            return condition;
        }

        // 叶子节点
        if (!jsonObject.TryGetValue<string>(KEY_OP, out string opText) || string.IsNullOrEmpty(opText))
        {
            throw new StructuredConditionException("条件缺少 op（操作符）。可选操作符：eq、ne、gt、ge(gte)、lt、le(lte)、in、nin、like、between。");
        }

        condition.Op = NormalizeOp(opText);

        if (condition.IsRaw)
        {
            if (!jsonObject.TryGetValue<string>(KEY_EXPRESSION, out string expression) || string.IsNullOrEmpty(expression))
            {
                throw new StructuredConditionException("raw 条件必须提供非空的 expression。");
            }

            condition.Expression = expression;
            return condition;
        }

        if (!SupportedOps.Contains(condition.Op))
        {
            throw new StructuredConditionException($"不支持的操作符 {opText}。可选操作符：eq、ne、gt、ge(gte)、lt、le(lte)、in、nin、like、between。");
        }

        if (!jsonObject.TryGetValue<string>(KEY_FIELD, out string field) || string.IsNullOrEmpty(field))
        {
            throw new StructuredConditionException($"操作符 {condition.Op} 的条件缺少 field（字段短键）。");
        }

        condition.Field = field;

        if (!jsonObject.TryGet<JsonNode>(KEY_VALUE, out JsonNode value) || value == null)
        {
            throw new StructuredConditionException($"操作符 {condition.Op} 的条件缺少 value。");
        }

        condition.Value = value;

        return condition;
    }

    /// <summary>
    /// 规范化逻辑取值
    /// </summary>
    /// <param name="logic"></param>
    /// <returns></returns>
    public static string NormalizeLogic(string logic)
    {
        string normalized = logic.Trim().ToLowerInvariant();
        if (normalized != LOGIC_AND && normalized != LOGIC_OR && normalized != LOGIC_NOT)
        {
            throw new StructuredConditionException($"不支持的逻辑 {logic}。可选逻辑：and、or、not。");
        }

        return normalized;
    }

    /// <summary>
    /// 规范化操作符取值（把别名归一到规范名，如 gte → ge、lte → le）
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    public static string NormalizeOp(string op)
    {
        if (string.IsNullOrEmpty(op))
        {
            return op;
        }

        string normalized = op.Trim().ToLowerInvariant();
        return OpSynonyms.TryGetValue(normalized, out string standard) ? standard : normalized;
    }

    /// <summary>
    /// 是否是受支持的操作符（不含 raw）
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    public static bool IsSupportedOp(string op)
    {
        return !string.IsNullOrEmpty(op) && SupportedOps.Contains(NormalizeOp(op));
    }

    /// <summary>
    /// 转换为 JSON 节点，本方法仅覆盖本类持载的形态（结构校验由 <see cref="Parse"/> 负责）
    /// </summary>
    /// <returns></returns>
    public JsonNode ToJson()
    {
        if (IsLogic)
        {
            JsonArray children = new JsonArray();
            if (Conditions != null)
            {
                foreach (StructuredQueryCondition child in Conditions)
                {
                    children.Add(child.ToJson());
                }
            }

            return new JsonObject().AddValue(KEY_LOGIC, Logic).Add(KEY_CONDITIONS, children);
        }

        if (IsRaw)
        {
            return new JsonObject().AddValue(KEY_OP, OP_RAW).AddValue(KEY_EXPRESSION, Expression);
        }

        JsonObject result = new JsonObject().AddValue(KEY_FIELD, Field).AddValue(KEY_OP, Op);
        if (Value != null)
        {
            result.Add(KEY_VALUE, Value);
        }

        return result;
    }
}
