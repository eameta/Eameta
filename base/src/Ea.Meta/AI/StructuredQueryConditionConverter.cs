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
using System.Globalization;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Json;

namespace Ea.AI;

/// <summary>
/// 结构化查询条件（对 AI 友好的 JSON）、排序与平台表达式 <see cref="Expression"/>、<see cref="OrderCollection"/> 的双向转换。
/// </summary>
/// <remarks>
/// <para>契约（filter）：</para>
/// <para>1. 顶层可以是扁平数组（数组内条件默认 and 连接），也可以是条件对象；</para>
/// <para>2. 条件对象要么是逻辑节点 {"logic":"and|or|not","conditions":[...]}（not 只接受一个子条件），要么是叶子节点 {"field":...,"op":...,"value":...}；</para>
/// <para>3. op 取值：eq、ne、gt、ge、lt、le、in、nin、like、between；</para>
/// <para>   其中 ge 的别名 gte、le 的别名 lte 作为输入同样接受，输出统一使用规范名 ge、le；</para>
/// <para>4. field 必须是实体字段短键（EntityField.ShortKey，面向 AI 隐藏真实列名），<b>不兼容实体字段名（EntityField.Name）</b>；</para>
/// <para>   短键不匹配时按未知字段报错，字段无短键时该字段不可用于本接口；不支持关联字段（含 [ ] 或 : 的引用）；</para>
/// <para>5. value：eq/ne/gt/ge/lt/le/like 为单值，in/nin 为一元数组，between 为二元数组（起、止）；</para>
/// <para>6. like 的 value 即匹配模式（如 %成都%），% 与 _ 的语义由平台数据驱动适配；</para>
/// <para>7. 值会按字段类型适配（含日期、数值、主键 Comb），类型不匹配时报错。</para>
/// <para>契约（sort）：</para>
/// <para>1. 形式为 [{"field":"字段短键","direction":"asc|desc"}]（field 必须是字段短键，不兼容字段名）；</para>
/// <para>2. direction 省略时为 asc；数组顺序即排序优先级。</para>
/// <para>反向转换：</para>
/// <para>1. 受支持的结构还原为上述同一契约（重新序列化时排序方向与操作符使用规范名，field 统一输出字段短键；字段无短键的表达式无法结构化，按第 2 条降级为 raw）；</para>
/// <para>2. 无法结构化的表达式（函数调用、算术、字段间比较、带数据源/关联前缀的变量、参数等）降级为 {"op":"raw","expression":"..."} 保留原文；</para>
/// <para>3. raw 条件的正向转换需要表达式解析器，请使用带 kernel 的重载；</para>
/// <para>4. raw 的 expression 是平台表达式原文，其中字段引用写作 ${真实字段名}（把短键替换为真实字段名由调用方负责，本类不做替换）。</para>
/// </remarks>
public static class StructuredQueryConditionConverter
{
    #region JSON → Expression

    /// <summary>
    /// 把结构化条件（JSON）转换为平台表达式。
    /// </summary>
    /// <param name="entity">条件所属实体（用于字段校验与值类型适配）</param>
    /// <param name="filter">结构化条件：条件数组或条件对象；为空时返回空</param>
    /// <returns>平台表达式；无条件时返回 null</returns>
    /// <remarks>本重载不支持 raw 条件（raw 需要表达式解析器），遇到时抛出 <see cref="StructuredConditionException"/>。</remarks>
    public static Expression ToCondition(Entity entity, JsonNode filter)
    {
        return ToCondition(null, entity, filter);
    }

    /// <summary>
    /// 把结构化条件（JSON）转换为平台表达式。
    /// </summary>
    /// <param name="kernel">内核（仅 raw 条件需要，可为 null）</param>
    /// <param name="entity">条件所属实体（用于字段校验与值类型适配）</param>
    /// <param name="filter">结构化条件：条件数组或条件对象；为空时返回空</param>
    /// <returns>平台表达式；无条件时返回 null</returns>
    public static Expression ToCondition(Kernel kernel, Entity entity, JsonNode filter)
    {
        ArgumentValidation.CheckNull(nameof(entity), entity);

        if (IsNullNode(filter))
        {
            return null;
        }

        if (filter is JsonArray array)
        {
            return ToConditionFromArray(kernel, entity, array);
        }

        if (filter is JsonObject)
        {
            return ToConditionFromItem(kernel, entity, StructuredQueryCondition.Parse(filter));
        }

        throw new StructuredConditionException("filter 必须是条件数组（默认 and 连接）或条件对象。");
    }

    /// <summary>
    /// 把排序（JSON）转换为平台排序集合。
    /// </summary>
    /// <param name="entity">排序字段所属实体</param>
    /// <param name="sort">排序：[{"field":...,"direction":"asc|desc"}]；为空时返回 null</param>
    /// <returns>平台排序集合；无排序时返回 null</returns>
    public static OrderCollection ToOrders(Entity entity, JsonNode sort)
    {
        ArgumentValidation.CheckNull(nameof(entity), entity);

        if (IsNullNode(sort))
        {
            return null;
        }

        if (!(sort is JsonArray array))
        {
            throw new StructuredConditionException("sort 必须是 [{\"field\":...,\"direction\":\"asc|desc\"}] 形式的数组。");
        }

        List<Order> orders = new List<Order>(array.Count);
        foreach (JsonNode item in array)
        {
            if (!(item is JsonObject jsonObject))
            {
                throw new StructuredConditionException("sort 的每一项都必须是 {\"field\":...,\"direction\":\"asc|desc\"} 形式的对象。");
            }

            if (!jsonObject.TryGetValue<string>(StructuredQueryCondition.KEY_FIELD, out string fieldRef) || string.IsNullOrEmpty(fieldRef))
            {
                throw new StructuredConditionException("sort 的每一项都必须提供 field（字段短键）。");
            }

            EntityField field = ResolveField(entity, fieldRef, "sort");
            OrderDirection direction = OrderDirection.Asc;
            if (jsonObject.TryGetValue<string>(StructuredQueryCondition.KEY_DIRECTION, out string directionText) && !string.IsNullOrEmpty(directionText))
            {
                switch (directionText.Trim().ToLowerInvariant())
                {
                    case StructuredQueryCondition.DIRECTION_ASC:
                        direction = OrderDirection.Asc;
                        break;

                    case StructuredQueryCondition.DIRECTION_DESC:
                        direction = OrderDirection.Desc;
                        break;

                    default:
                        throw new StructuredConditionException($"不支持的排序方向 {directionText}。可选方向：asc、desc。");
                }
            }

            orders.Add(new Order(new VariableExpression(field.Name), direction));
        }

        return orders.Count == 0 ? null : new OrderCollection(orders.ToArray());
    }

    #endregion

    #region Expression → JSON

    /// <summary>
    /// 把平台表达式转换为结构化条件（JSON）。
    /// </summary>
    /// <param name="entity">条件所属实体（用于字段名校验）</param>
    /// <param name="condition">平台表达式</param>
    /// <returns>结构化条件；无条件时返回 null</returns>
    public static JsonObject FromCondition(Entity entity, Expression condition)
    {
        ArgumentValidation.CheckNull(nameof(entity), entity);

        if (Expression.IsNullOrEmpty(condition))
        {
            return null;
        }

        return FromExpression(entity, condition);
    }

    /// <summary>
    /// 把平台排序集合转换为结构化排序（JSON）。
    /// </summary>
    /// <param name="entity">排序字段所属实体</param>
    /// <param name="orders">平台排序集合</param>
    /// <returns>结构化排序；无排序时返回 null</returns>
    public static JsonArray FromOrders(Entity entity, OrderCollection orders)
    {
        ArgumentValidation.CheckNull(nameof(entity), entity);

        if (orders == null)
        {
            return null;
        }

        JsonArray result = new JsonArray();
        foreach (Order order in orders)
        {
            JsonObject item = new JsonObject();
            if (TryGetFieldRef(entity, order.Expression, out string fieldRef))
            {
                item.AddValue(StructuredQueryCondition.KEY_FIELD, fieldRef);
            }
            else
            {
                // 非字段排序（如表达式排序）或字段无短键时保留原文，保证信息不丢失
                item.AddValue(StructuredQueryCondition.KEY_FIELD, order.Expression?.ToString() ?? string.Empty);
            }

            item.AddValue(StructuredQueryCondition.KEY_DIRECTION,
                order.Direction == OrderDirection.Desc ? StructuredQueryCondition.DIRECTION_DESC : StructuredQueryCondition.DIRECTION_ASC);
            result.Add(item);
        }

        return result.Count == 0 ? null : result;
    }

    #endregion

    #region JSON → Expression 内部实现

    /// <summary>
    /// 数组条件：默认 and 连接
    /// </summary>
    private static Expression ToConditionFromArray(Kernel kernel, Entity entity, JsonArray array)
    {
        List<Expression> expressions = new List<Expression>(array.Count);
        foreach (JsonNode item in array)
        {
            Expression expression = ToCondition(kernel, entity, item);
            if (!Expression.IsNullOrEmpty(expression))
            {
                expressions.Add(expression);
            }
        }

        return CombineLogical(StructuredQueryCondition.LOGIC_AND, expressions);
    }

    /// <summary>
    /// 按给定顺序把条件用 and/or 连接（左结合）。
    /// 不能直接用 Expression.And(IEnumerable)，它是逆序折叠的（见 Expression.cs 的 And/Or 实现），
    /// 会使反向转换时的条件顺序与输入相反、往返不稳定。
    /// </summary>
    private static Expression CombineLogical(string logic, List<Expression> children)
    {
        if (children == null || children.Count == 0)
        {
            return null;
        }

        if (children.Count == 1)
        {
            return children[0];
        }

        Expression result = children[0];
        for (int i = 1; i < children.Count; i++)
        {
            result = logic == StructuredQueryCondition.LOGIC_OR
                ? Expression.Or(result, children[i])
                : Expression.And(result, children[i]);
        }

        return result;
    }

    /// <summary>
    /// 单个条件节点
    /// </summary>
    private static Expression ToConditionFromItem(Kernel kernel, Entity entity, StructuredQueryCondition condition)
    {
        if (condition.IsLogic)
        {
            List<Expression> children = new List<Expression>(condition.Conditions.Count);
            foreach (StructuredQueryCondition child in condition.Conditions)
            {
                Expression expression = ToConditionFromItem(kernel, entity, child);
                if (!Expression.IsNullOrEmpty(expression))
                {
                    children.Add(expression);
                }
            }

            if (children.Count == 0)
            {
                return null;
            }

            switch (condition.Logic)
            {
                case StructuredQueryCondition.LOGIC_AND:
                    return CombineLogical(StructuredQueryCondition.LOGIC_AND, children);

                case StructuredQueryCondition.LOGIC_OR:
                    return CombineLogical(StructuredQueryCondition.LOGIC_OR, children);

                case StructuredQueryCondition.LOGIC_NOT:
                    return Expression.Not(CombineLogical(StructuredQueryCondition.LOGIC_OR, children));

                default:
                    throw new StructuredConditionException($"不支持的逻辑 {condition.Logic}。可选逻辑：and、or、not。");
            }
        }

        if (condition.IsRaw)
        {
            if (kernel == null)
            {
                throw new StructuredConditionException("raw 条件需要表达式解析器，请使用带 kernel 的 ToCondition 重载。");
            }

            try
            {
                return ExpressionParser.Parse(kernel, condition.Expression);
            }
            catch (Exception ex)
            {
                throw new StructuredConditionException($"raw 条件表达式解析失败：{ex.Message}", ex);
            }
        }

        EntityField field = ResolveField(entity, condition.Field, condition.Op);
        VariableExpression variable = new VariableExpression(field.Name);

        switch (condition.Op)
        {
            case StructuredQueryCondition.OP_EQ:
                return RelationalExpression.Create(RelationalOperator.Eq, variable, CreateValue(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_NE:
                return RelationalExpression.Create(RelationalOperator.Ne, variable, CreateValue(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_GT:
                return RelationalExpression.Create(RelationalOperator.Gt, variable, CreateValue(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_GE:
                return RelationalExpression.Create(RelationalOperator.Ge, variable, CreateValue(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_LT:
                return RelationalExpression.Create(RelationalOperator.Lt, variable, CreateValue(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_LE:
                return RelationalExpression.Create(RelationalOperator.Le, variable, CreateValue(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_LIKE:
                return new LikeExpression(variable, LikeMatchMode.Advance, GetTextValue(condition.Value, condition.Op));

            case StructuredQueryCondition.OP_IN:
                return new InExpression(variable, CreateItems(field, condition.Value, condition.Op));

            case StructuredQueryCondition.OP_NIN:
                return Expression.Not(new InExpression(variable, CreateItems(field, condition.Value, condition.Op)));

            case StructuredQueryCondition.OP_BETWEEN:
                {
                    Expression[] range = CreateItems(field, condition.Value, condition.Op);
                    if (range.Length != 2)
                    {
                        throw new StructuredConditionException($"操作符 between 的 value 必须是二元数组（起、止），当前为 {range.Length} 个元素。");
                    }

                    return new BetweenExpression(variable, range[0], range[1]);
                }

            default:
                throw new StructuredConditionException($"不支持的操作符 {condition.Op}。可选操作符：eq、ne、gt、ge(gte)、lt、le(lte)、in、nin、like、between。");
        }
    }

    #endregion

    #region Expression → JSON 内部实现

    /// <summary>
    /// 表达式 → 结构化条件
    /// </summary>
    private static JsonObject FromExpression(Entity entity, Expression expression)
    {
        if (expression is AndExpression andExpression)
        {
            return FromLogical(entity, StructuredQueryCondition.LOGIC_AND, andExpression);
        }

        if (expression is OrExpression orExpression)
        {
            return FromLogical(entity, StructuredQueryCondition.LOGIC_OR, orExpression);
        }

        if (expression is NotExpression notExpression)
        {
            // not(in(...)) 还原为 nin，其余 not 还原为逻辑节点
            if (notExpression.Left is InExpression inExpression)
            {
                return FromIn(entity, inExpression, StructuredQueryCondition.OP_NIN);
            }

            JsonArray children = new JsonArray();
            children.Add(FromExpression(entity, notExpression.Left));
            return new JsonObject()
                .AddValue(StructuredQueryCondition.KEY_LOGIC, StructuredQueryCondition.LOGIC_NOT)
                .Add(StructuredQueryCondition.KEY_CONDITIONS, children);
        }

        if (expression is RelationalExpression relationalExpression)
        {
            return FromRelational(entity, relationalExpression);
        }

        if (expression is InExpression inExpression1)
        {
            return FromIn(entity, inExpression1, StructuredQueryCondition.OP_IN);
        }

        if (expression is LikeExpression likeExpression)
        {
            return FromLike(entity, likeExpression);
        }

        if (expression is BetweenExpression betweenExpression)
        {
            return FromBetween(entity, betweenExpression);
        }

        return FromRaw(expression);
    }

    /// <summary>
    /// 逻辑节点 → 结构化条件
    /// </summary>
    private static JsonObject FromLogical(Entity entity, string logic, LogicalExpression expression)
    {
        JsonArray children = new JsonArray();
        if (expression.Left != null)
        {
            children.Add(FromExpression(entity, expression.Left));
        }

        if (expression.Right != null)
        {
            children.Add(FromExpression(entity, expression.Right));
        }

        return new JsonObject()
            .AddValue(StructuredQueryCondition.KEY_LOGIC, logic)
            .Add(StructuredQueryCondition.KEY_CONDITIONS, children);
    }

    /// <summary>
    /// 比较表达式 → 结构化条件
    /// </summary>
    private static JsonObject FromRelational(Entity entity, RelationalExpression expression)
    {
        string op = GetOpName(expression.GetRelationalOperator());
        if (op == null || !TryGetFieldRef(entity, expression.Left, out string fieldRef) || !TryGetValueNode(expression.Right, out JsonNode value))
        {
            return FromRaw(expression);
        }

        return new JsonObject()
            .AddValue(StructuredQueryCondition.KEY_FIELD, fieldRef)
            .AddValue(StructuredQueryCondition.KEY_OP, op)
            .Add(StructuredQueryCondition.KEY_VALUE, value);
    }

    /// <summary>
    /// in 表达式 → 结构化条件
    /// </summary>
    private static JsonObject FromIn(Entity entity, InExpression expression, string op)
    {
        if (!TryGetFieldRef(entity, expression.Left, out string fieldRef))
        {
            return FromRaw(expression);
        }

        Expression[] items = expression.GetRights();
        JsonArray values = new JsonArray();
        foreach (Expression item in items)
        {
            if (!TryGetValueNode(item, out JsonNode value))
            {
                return FromRaw(expression);
            }

            values.Add(value);
        }

        return new JsonObject()
            .AddValue(StructuredQueryCondition.KEY_FIELD, fieldRef)
            .AddValue(StructuredQueryCondition.KEY_OP, op)
            .Add(StructuredQueryCondition.KEY_VALUE, values);
    }

    /// <summary>
    /// like 表达式 → 结构化条件
    /// </summary>
    private static JsonObject FromLike(Entity entity, LikeExpression expression)
    {
        if (!TryGetFieldRef(entity, expression.Left, out string fieldRef) || !TryGetValueNode(expression.Pattern, out JsonNode value))
        {
            return FromRaw(expression);
        }

        return new JsonObject()
            .AddValue(StructuredQueryCondition.KEY_FIELD, fieldRef)
            .AddValue(StructuredQueryCondition.KEY_OP, StructuredQueryCondition.OP_LIKE)
            .Add(StructuredQueryCondition.KEY_VALUE, value);
    }

    /// <summary>
    /// between 表达式 → 结构化条件
    /// </summary>
    private static JsonObject FromBetween(Entity entity, BetweenExpression expression)
    {
        if (!TryGetFieldRef(entity, expression.Target, out string fieldRef)
            || !TryGetValueNode(expression.Start, out JsonNode start)
            || !TryGetValueNode(expression.End, out JsonNode end))
        {
            return FromRaw(expression);
        }

        return new JsonObject()
            .AddValue(StructuredQueryCondition.KEY_FIELD, fieldRef)
            .AddValue(StructuredQueryCondition.KEY_OP, StructuredQueryCondition.OP_BETWEEN)
            .Add(StructuredQueryCondition.KEY_VALUE, new JsonArray().Add(start).Add(end));
    }

    /// <summary>
    /// 无法结构化时的降级形态：保留表达式原文
    /// </summary>
    private static JsonObject FromRaw(Expression expression)
    {
        return new JsonObject()
            .AddValue(StructuredQueryCondition.KEY_OP, StructuredQueryCondition.OP_RAW)
            .AddValue(StructuredQueryCondition.KEY_EXPRESSION, expression.ToString());
    }

    /// <summary>
    /// 读取关系操作符对应的契约操作符名
    /// </summary>
    private static string GetOpName(RelationalOperator relationalOperator)
    {
        switch (relationalOperator)
        {
            case RelationalOperator.Eq:
                return StructuredQueryCondition.OP_EQ;

            case RelationalOperator.Ne:
                return StructuredQueryCondition.OP_NE;

            case RelationalOperator.Gt:
                return StructuredQueryCondition.OP_GT;

            case RelationalOperator.Ge:
                return StructuredQueryCondition.OP_GE;

            case RelationalOperator.Lt:
                return StructuredQueryCondition.OP_LT;

            case RelationalOperator.Le:
                return StructuredQueryCondition.OP_LE;

            case RelationalOperator.In:
                return StructuredQueryCondition.OP_IN;

            case RelationalOperator.Like:
                return StructuredQueryCondition.OP_LIKE;

            default:
                return null;
        }
    }

    /// <summary>
    /// 读取单个值的 JSON 节点
    /// </summary>
    private static bool TryGetValueNode(Expression expression, out JsonNode value)
    {
        value = null;
        if (!(expression is ValueExpression valueExpression))
        {
            return false;
        }

        object raw = valueExpression.ObjectValue;
        if (raw == null)
        {
            return false;
        }

        value = JsonValue.Create(raw);
        return true;
    }

    /// <summary>
    /// 读取单实体字段引用（关联字段、非变量引用一律视为不可结构化），
    /// 输出对外的字段标识：字段短键（<see cref="EntityField.ShortKey"/>）；
    /// 字段无短键时本接口无法表达该字段，视为不可结构化（降级 raw）。
    /// </summary>
    private static bool TryGetFieldRef(Entity entity, Expression expression, out string fieldRef)
    {
        fieldRef = null;
        if (!(expression is VariableExpression variable) || variable.VariableName == null)
        {
            return false;
        }

        VariableName variableName = variable.VariableName;
        if (!string.IsNullOrEmpty(variableName.SourcePrefix) || !string.IsNullOrEmpty(variableName.JoinPrefix))
        {
            // 带数据源前缀或关联前缀的引用不在本契约范围内
            return false;
        }

        if (string.IsNullOrEmpty(variableName.FieldName))
        {
            return false;
        }

        if (entity.Fields == null || !entity.Fields.Contains(variableName.FieldName))
        {
            return false;
        }

        EntityField field = entity.Fields[variableName.FieldName];
        if (string.IsNullOrEmpty(field.ShortKey))
        {
            // 本接口只认短键：字段没有短键即无法对外表达，按不可结构化处理（降级 raw）
            return false;
        }

        fieldRef = field.ShortKey;
        return true;
    }

    #endregion

    #region 字段与值

    /// <summary>
    /// 校验并读取字段（field 必须是字段短键，<b>不兼容实体字段名</b>）
    /// </summary>
    /// <param name="entity">字段所属实体</param>
    /// <param name="fieldRef">字段短键</param>
    /// <param name="op">出错提示用的场景名（filter 的操作符、sort 等），可为空</param>
    /// <returns>实体字段</returns>
    private static EntityField ResolveField(Entity entity, string fieldRef, string op)
    {
        if (string.IsNullOrEmpty(fieldRef))
        {
            throw new StructuredConditionException(op == null
                ? "缺少字段标识（字段短键）。"
                : $"操作符 {op} 的条件缺少 field（字段短键）。");
        }

        if (fieldRef.IndexOf(VariableExpression.JOIN_PREFIX_BEGIN_CHAR) >= 0
            || fieldRef.IndexOf(VariableExpression.JOIN_PREFIX_END_CHAR) >= 0
            || fieldRef.IndexOf(VariableExpression.SOURCE_PREFIX_DIVIDER_CHAR) >= 0)
        {
            throw new StructuredConditionException($"本接口不支持关联字段（含 [ ] 或 : 的引用）：{fieldRef}。请使用当前实体的字段短键。");
        }

        if (!TryResolveField(entity, fieldRef, out EntityField field))
        {
            throw new StructuredConditionException($"未知字段短键 {fieldRef}。当前实体的可用字段（短键）：{GetFieldRefs(entity)}。");
        }

        return field;
    }

    /// <summary>
    /// 按字段短键解析实体字段：对外校验的公共入口，<b>只认短键</b>，不兼容实体字段名。
    /// </summary>
    /// <param name="entity">字段所属实体</param>
    /// <param name="fieldRef">字段短键</param>
    /// <returns>实体字段</returns>
    /// <remarks>短键未知、为空或含关联前缀时抛出 <see cref="StructuredConditionException"/>，错误提示只列短键，不泄露真实字段名。</remarks>
    public static EntityField ResolveFieldByShortKey(Entity entity, string fieldRef)
    {
        ArgumentValidation.CheckNull(nameof(entity), entity);
        return ResolveField(entity, fieldRef, null);
    }

    /// <summary>
    /// 按字段短键（<see cref="EntityField.ShortKey"/>，区分大小写）精确匹配字段；<b>不按字段名（<see cref="EntityField.Name"/>）匹配</b>。
    /// </summary>
    /// <remarks>
    /// 这里遍历字段集合而不是用 <see cref="EntityFieldCollection.GetByShortKey"/>：后者依赖短键字典，
    /// 而该字典只在集合为字段自动生成短键时登记，对已有非空短键的字段不登记。
    /// </remarks>
    private static bool TryResolveField(Entity entity, string fieldRef, out EntityField field)
    {
        field = null;
        if (string.IsNullOrEmpty(fieldRef) || entity.Fields == null)
        {
            return false;
        }

        foreach (EntityField item in entity.Fields)
        {
            if (!string.IsNullOrEmpty(item.ShortKey) && string.Equals(item.ShortKey, fieldRef, StringComparison.Ordinal))
            {
                field = item;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 列出实体字段标识（字段短键，用于错误提示，避免过长）。
    /// <b>只列出有短键的字段</b>：本接口只认短键，无短键的字段不可使用，提示中也不出现真实字段名。
    /// </summary>
    private static string GetFieldRefs(Entity entity)
    {
        if (entity.Fields == null || entity.Fields.Count == 0)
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
                // 无短键的字段不可用于本接口，也不在提示中出现真实字段名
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
    /// 读取单值并转换为值表达式
    /// </summary>
    private static ValueExpression CreateValue(EntityField field, JsonNode node, string op)
    {
        return CreateValueExpression(field, GetSingleValue(node, op), op);
    }

    /// <summary>
    /// 读取数组值并转换为值表达式数组
    /// </summary>
    private static Expression[] CreateItems(EntityField field, JsonNode node, string op)
    {
        if (!(node is JsonArray array) || array.Count == 0)
        {
            throw new StructuredConditionException($"操作符 {op} 的 value 必须是非空数组。");
        }

        List<Expression> items = new List<Expression>(array.Count);
        foreach (JsonNode item in array)
        {
            items.Add(CreateValueExpression(field, GetSingleValue(item, op), op));
        }

        return items.ToArray();
    }

    /// <summary>
    /// 读取字符串值（like 用）
    /// </summary>
    private static string GetTextValue(JsonNode node, string op)
    {
        object raw = GetSingleValue(node, op);
        string text = Convert.ToString(raw, CultureInfo.InvariantCulture);
        if (string.IsNullOrEmpty(text))
        {
            throw new StructuredConditionException($"操作符 {op} 的 value 不能为空字符串。");
        }

        return text;
    }

    /// <summary>
    /// 从 JSON 节点读取单个原始值
    /// </summary>
    private static object GetSingleValue(JsonNode node, string op)
    {
        if (IsNullNode(node))
        {
            throw new StructuredConditionException($"操作符 {op} 的 value 不能为空。");
        }

        if (!(node is JsonValue jsonValue))
        {
            throw new StructuredConditionException($"操作符 {op} 的 value 必须是单个值，不能是数组或对象。");
        }

        object raw = jsonValue.Value;
        if (raw == null)
        {
            throw new StructuredConditionException($"操作符 {op} 的 value 不能为空。");
        }

        return raw;
    }

    /// <summary>
    /// 按字段类型适配原始值并转换为值表达式
    /// </summary>
    private static ValueExpression CreateValueExpression(EntityField field, object raw, string op)
    {
        Type netType = field.DataType?.NetType;
        Type targetType = netType == null ? null : (Nullable.GetUnderlyingType(netType) ?? netType);

        try
        {
            if (targetType == typeof(Comb) || raw is Comb)
            {
                if (raw is Comb combValue)
                {
                    return ValueExpression.Create(combValue);
                }

                if (!Comb.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), out Comb parsed)
                    || parsed.IsEmpty)
                {
                    throw new StructuredConditionException($"字段 {field.ShortKey} 的值 {raw} 不是合法的主键值（Comb）。");
                }

                return ValueExpression.Create(parsed);
            }

            if (targetType == null || targetType == typeof(object))
            {
                return CreatePlainValue(raw, field, op);
            }

            object converted = raw.GetType() == targetType
                ? raw
                : Convert.ChangeType(raw, targetType, CultureInfo.InvariantCulture);
            return CreatePlainValue(converted, field, op);
        }
        catch (StructuredConditionException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new StructuredConditionException($"字段 {field.ShortKey} 的值 {raw} 不合法（字段类型 {netType?.Name ?? "未知"}）：{ex.Message}", ex);
        }
    }

    /// <summary>
    /// 由原始值创建值表达式
    /// </summary>
    private static ValueExpression CreatePlainValue(object value, EntityField field, string op)
    {
        if (value == null)
        {
            throw new StructuredConditionException($"字段 {field.ShortKey} 的值为空，暂不支持与空值比较。");
        }

        // ValueExpression.Create 不识别 long（会退化为字符串），此处显式处理
        if (value is long longValue)
        {
            return new Int64Expression(longValue);
        }

        return ValueExpression.Create(value);
    }

    /// <summary>
    /// 是否是空节点（null 或 JSON null）
    /// </summary>
    private static bool IsNullNode(JsonNode node)
    {
        return node == null || (node is JsonValue jsonValue && jsonValue.Value == null);
    }

    #endregion
}
