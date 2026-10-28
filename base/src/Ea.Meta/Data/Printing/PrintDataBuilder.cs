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
using System.Reflection;
using Ea.Data.Expressive;
using Ea.Json;

namespace Ea.Data.Printing
{
    /// <summary>
    /// 打印数据组装：把查询到的数据行转换成打印引擎（hiprint）可直接消费的 JSON 数据。
    /// <para>
    /// 本类与打印引擎无关（引擎私有格式由模板类型负责），只做三件事：
    /// 1) 按打印操作的可读字段裁剪，保证打印不越权；
    /// 2) 用字段格式化器把原始值转成显示文本，保证与列表界面显示一致；
    /// 3) 把主从打印的从表数据以<strong>数组字段</strong>挂到主行上
    /// （hiprint 的 table 元素正是按“数据源字段 + 数组行”渲染的）。
    /// </para>
    /// <para>
    /// 主行的键取 <see cref="Bfield.Name"/>（模板中的字段引用即此名），取值时按
    /// <c>Bfield.EntityFieldName</c> 从数据行读取；明细数组的键取从表名
    /// （<see cref="Bentity.EntityName"/>）。
    /// </para>
    /// </summary>
    public static class PrintDataBuilder
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly object formatterLock = new object();
        private static Dictionary<Type, IBfieldFormatter> formatters;
        private static Dictionary<Type, IBfieldFormatter> resolvedFormatters;

        /// <summary>
        /// 组装打印数据（每行一个 JSON 对象，主从的从表数据以数组字段承载）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation">打印操作（可读字段决定输出哪些字段、明细数组取哪些从表）</param>
        /// <param name="rows">查询结果行</param>
        /// <returns></returns>
        public static JsonArray BuildRows(IRunningContext runningContext, PrintOperation operation, IEnumerable<Edata> rows)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(operation), operation);
            ArgumentValidation.CheckNull(nameof(rows), rows);

            JsonArray results = new JsonArray();
            foreach (Edata row in rows)
            {
                results.Add(BuildRow(runningContext, operation, row));
            }
            return results;
        }

        /// <summary>
        /// 组装单行打印数据。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation">打印操作（提供归属表、可读字段与明细来源）</param>
        /// <param name="data">数据行</param>
        /// <returns></returns>
        public static JsonObject BuildRow(IRunningContext runningContext, PrintOperation operation, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(operation), operation);
            ArgumentValidation.CheckNull(nameof(data), data);

            // 主表字段按可读字段裁剪（可读字段之外的数据一律不带出）
            JsonObject result = BuildFieldValues(runningContext, operation.Bentity, operation.Readables.Fields, data, null);

            foreach (JoinBentity joinEntity in operation.Readables.Joins)
            {
                Bentity joinedBentity = joinEntity.Bentity;
                if (joinedBentity == null)
                {
                    continue;
                }

                if (IsRadiantJoin(joinEntity))
                {
                    // 发散（一对多）：作为明细数组输出，键 = join 片段（前端明细表格元素的 options.field）
                    if (!joinedBentity.IsChild)
                    {
                        // 只有从表才作为明细数组输出（引用表等一对一关联不在这里输出）
                        continue;
                    }

                    string key = joinEntity.Join;
                    if (string.IsNullOrEmpty(key))
                    {
                        continue;
                    }

                    if (result.ContainsKey(key))
                    {
                        // 明细键与主表字段同名时不覆盖主表字段值
                        Logger.WarnFormat("Print detail field \"{0}\" conflicts with a bfield of \"{1}\".", key, operation.EntityName);
                        continue;
                    }

                    result.Add(key, BuildDetailRows(runningContext, joinEntity, data));
                }
                else
                {
                    // 不发散（一对一）：按字段平铺，键 = join.字段名（如 +Cus.Tel），避免与主表同名字段混淆
                    Edata joined = GetJoinedData(runningContext, data, joinEntity.Join);
                    if (joined == null)
                    {
                        continue;
                    }

                    AppendFieldValues(result, runningContext, joinedBentity, joinEntity.Fields, joined, joinEntity.Join);
                }
            }

            return result;
        }

        /// <summary>
        /// join 字段的分隔符：join 片段 + 字段名（如 <c>-Parent(Cus).Tel</c>）。
        /// 必须与 <c>GetPrintTemplateFields</c> 里的同名常量一致（设计期字段名 = 打印数据的键）。
        /// </summary>
        private const string JoinSeparator = ".";

        /// <summary>
        /// 该 join 是否发散（发散 = 一对多，会产生多行，要按明细表格处理）。
        /// <para>
        /// 判定见 <see cref="JoinSequence.IsRadiant"/>：正向序列一律不发散；负向序列里存在
        /// “非一对一”的片段即发散。<see cref="JoinBentity.JoinSequence"/> 是相对父表的序列，
        /// 本类只处理根级/明细的直接下级 join（其 Join 均为单片段），故直接用本层判定。
        /// </para>
        /// </summary>
        /// <param name="joinEntity"></param>
        /// <returns></returns>
        private static bool IsRadiantJoin(JoinBentity joinEntity)
        {
            JoinSequence joinSequence = joinEntity == null ? null : joinEntity.JoinSequence;
            return joinSequence != null && joinSequence.IsRadiant;
        }

        /// <summary>
        /// 取某个 join 的数据行：优先用查询结果里已分发好的 join 数据，没有再按需回查库。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host">主行（或明细行）</param>
        /// <param name="joinPrefix">join 片段</param>
        /// <returns>取不到时返回空引用</returns>
        private static Edata GetJoinedData(IRunningContext runningContext, Edata host, string joinPrefix)
        {
            if (host == null || string.IsNullOrEmpty(joinPrefix))
            {
                return null;
            }

            if (host.TryGetJoin(joinPrefix, out Edata joined) && joined != null)
            {
                return joined;
            }

            try
            {
                return host.GetJoin(runningContext, joinPrefix);
            }
            catch (Exception ex)
            {
                Logger.WarnFormat("Fail to read joined data of \"{0}\": {1}", joinPrefix, ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 组装某个从表（子表）的明细行。
        /// <para>
        /// 明细行按该从表在可读字段里选中的字段裁剪，因此明细同样不会带出可读字段之外的数据。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="detailJoin">从表在可读字段里的关联（带已解析的关联序列）</param>
        /// <param name="host">主表数据行</param>
        /// <returns></returns>
        private static JsonArray BuildDetailRows(IRunningContext runningContext, JoinBentity detailJoin, Edata host)
        {
            JsonArray results = new JsonArray();

            Bentity bentity = detailJoin.Bentity;
            JoinSequence joinSequence = detailJoin.JoinSequence;
            if (bentity == null || joinSequence == null)
            {
                return results;
            }

            // 子表的子表：发散的（如明细下的序列号明细）展开成多行；不发散的平铺进本行
            List<JoinBentity> radiantChildren = new List<JoinBentity>();
            foreach (JoinBentity childJoin in detailJoin.Joins)
            {
                if (IsRadiantJoin(childJoin) && childJoin.Bentity != null)
                {
                    radiantChildren.Add(childJoin);
                }
            }

            foreach (Edata child in joinSequence.Inquiry(runningContext, host, null))
            {
                foreach (List<Edata> combination in Cartesian(runningContext, child, radiantChildren))
                {
                    JsonObject row = BuildFieldValues(runningContext, bentity, detailJoin.Fields, child, null);

                    // 不发散的下级：平铺进本行（键 = 下级 join.字段）
                    foreach (JoinBentity childJoin in detailJoin.Joins)
                    {
                        if (IsRadiantJoin(childJoin))
                        {
                            continue;
                        }

                        Edata joined = GetJoinedData(runningContext, child, childJoin.Join);
                        if (joined != null)
                        {
                            AppendFieldValues(row, runningContext, childJoin.Bentity, childJoin.Fields, joined, childJoin.Join);
                        }
                    }

                    // 发散下级的当前组合：平铺进本行（键 = 下级 join.字段）
                    for (int i = 0; i < radiantChildren.Count; i++)
                    {
                        Edata item = combination[i];
                        if (item == null)
                        {
                            continue;
                        }

                        JoinBentity childJoin = radiantChildren[i];
                        AppendFieldValues(row, runningContext, childJoin.Bentity, childJoin.Fields, item, childJoin.Join);
                    }

                    results.Add(row);
                }
            }
            return results;
        }

        /// <summary>
        /// 展开发散下级的组合（笛卡尔积）：一条明细 × 每个下级行 = 一条明细行，
        /// 其余字段在各行重复（这样 hiprint 的 table 元素能直接按数组行渲染）。
        /// 某个下级没有数据时按“一个空组合”处理，保证明细行本身仍然输出（下级字段留空）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host">明细行</param>
        /// <param name="joins">发散的下一级 join</param>
        /// <returns></returns>
        private static List<List<Edata>> Cartesian(IRunningContext runningContext, Edata host, List<JoinBentity> joins)
        {
            List<List<Edata>> combinations = new List<List<Edata>> { new List<Edata>() };
            if (joins == null || joins.Count == 0)
            {
                return combinations;
            }

            foreach (JoinBentity join in joins)
            {
                List<Edata> items = new List<Edata>();
                JoinSequence sequence = join.JoinSequence;
                if (sequence != null)
                {
                    try
                    {
                        items.AddRange(sequence.Inquiry(runningContext, host, null));
                    }
                    catch (Exception ex)
                    {
                        Logger.WarnFormat("Fail to inquiry joined data of \"{0}\": {1}", join.Join, ex.Message);
                    }
                }

                if (items.Count == 0)
                {
                    items.Add(null);
                }

                List<List<Edata>> expanded = new List<List<Edata>>();
                foreach (List<Edata> prefix in combinations)
                {
                    foreach (Edata item in items)
                    {
                        expanded.Add(new List<Edata>(prefix) { item });
                    }
                }

                combinations = expanded;
            }

            return combinations;
        }

        /// <summary>
        /// 按字段范围组装字段值（键为字段名；带 join 片段时键为 <c>join.字段名</c>，值为显示文本）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity">字段所属表</param>
        /// <param name="fields">字段范围（为空引用时不裁剪）</param>
        /// <param name="data">数据行（join 字段时传该 join 的数据行）</param>
        /// <param name="joinPrefix">join 片段（主表/明细行传空引用）</param>
        /// <returns></returns>
        private static JsonObject BuildFieldValues(IRunningContext runningContext, Bentity bentity, BentityBfields fields, Edata data, string joinPrefix)
        {
            JsonObject result = new JsonObject();
            AppendFieldValues(result, runningContext, bentity, fields, data, joinPrefix);
            return result;
        }

        /// <summary>
        /// 把某个表的字段值追加到目标对象（已存在的键不覆盖：主表字段优先）。
        /// </summary>
        /// <param name="result">目标对象</param>
        /// <param name="runningContext"></param>
        /// <param name="bentity">字段所属表</param>
        /// <param name="fields">字段范围（为空引用时不裁剪）</param>
        /// <param name="data">数据行</param>
        /// <param name="joinPrefix">join 片段（为空时键就是字段名）</param>
        private static void AppendFieldValues(JsonObject result, IRunningContext runningContext, Bentity bentity, BentityBfields fields, Edata data, string joinPrefix)
        {
            if (result == null || bentity == null || data == null)
            {
                return;
            }

            foreach (Bfield bfield in bentity.Fields)
            {
                // 字段范围之外的数据一律不带出
                if (fields != null && !fields.IsInclude(bfield.Name))
                {
                    continue;
                }

                string key = string.IsNullOrEmpty(joinPrefix)
                    ? bfield.Name
                    : string.Concat(joinPrefix, JoinSeparator, bfield.Name);
                if (result.ContainsKey(key))
                {
                    continue;
                }

                result.AddValue(key, FormatValue(runningContext, bfield, data));
            }
        }

        /// <summary>
        /// 获取指定字段在数据行中的显示文本：优先用字段格式化器，其次回退原始值。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string FormatValue(IRunningContext runningContext, Bfield bfield, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            ArgumentValidation.CheckNull(nameof(data), data);

            IBfieldFormatter formatter = GetFormatter(runningContext, bfield);
            if (formatter != null)
            {
                try
                {
                    return formatter.Format(runningContext, bfield, data);
                }
                catch (Exception ex)
                {
                    Logger.Error(bfield, $"Fail to format value of bfield \"{bfield.Name}\".", ex);
                }
            }

            // 字段自身的格式化（多数字段类型未实现“数据行”格式化，此时静默回退原始值）
            try
            {
                return bfield.Format(runningContext, data, null);
            }
            catch (NotImplementedException)
            {
            }
            catch (Exception ex)
            {
                Logger.Error(bfield, $"Fail to format value of bfield \"{bfield.Name}\".", ex);
            }

            try
            {
                return data.GetString(GetEntityFieldName(bfield));
            }
            catch (Exception ex)
            {
                Logger.Error(bfield, $"Fail to read value of bfield \"{bfield.Name}\".", ex);
                return null;
            }
        }

        /// <summary>
        /// 字段在数据行中的列名（字段可能映射多个列，取第一列）
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        private static string GetEntityFieldName(Bfield bfield)
        {
            IList<EntityField> entityFields = bfield.EntityFields;
            if (entityFields != null && entityFields.Count > 0)
            {
                return entityFields[0].Name;
            }
            return bfield.Name;
        }

        /// <summary>
        /// 按字段类型查找格式化器（平台内字段格式化器按字段类型实现，未实现时返回空引用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        private static IBfieldFormatter GetFormatter(IRunningContext runningContext, Bfield bfield)
        {
            Type bfieldType = bfield.GetType();
            Dictionary<Type, IBfieldFormatter> resolved = resolvedFormatters;
            if (resolved != null && resolved.TryGetValue(bfieldType, out IBfieldFormatter cached))
            {
                return cached;
            }

            lock (formatterLock)
            {
                EnsureFormatters(runningContext);

                IBfieldFormatter result = null;
                Type currentType = bfieldType;
                while (currentType != null && currentType != typeof(object))
                {
                    if (formatters.TryGetValue(currentType, out result))
                    {
                        break;
                    }
                    currentType = currentType.BaseType;
                }

                // 缓存“字段实际类型 -> 命中结果”（含未命中的情况）
                resolvedFormatters[bfieldType] = result;
                return result;
            }
        }

        /// <summary>
        /// 收集平台内的字段格式化器（按字段类型索引）
        /// </summary>
        /// <param name="runningContext"></param>
        private static void EnsureFormatters(IRunningContext runningContext)
        {
            if (formatters != null)
            {
                return;
            }

            formatters = new Dictionary<Type, IBfieldFormatter>();
            resolvedFormatters = new Dictionary<Type, IBfieldFormatter>();
            foreach (IBfieldFormatter formatter in runningContext.Kernel.Extension.CreateInstances<IBfieldFormatter>())
            {
                if (formatter.BfieldType != null && !formatters.ContainsKey(formatter.BfieldType))
                {
                    formatters.Add(formatter.BfieldType, formatter);
                }
            }
        }
    }
}
