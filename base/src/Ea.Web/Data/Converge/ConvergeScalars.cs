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
using System.Runtime.InteropServices;
using Ea.Xml;

namespace Ea.Web.Data.Converge
{
    /// <summary>
    /// 列表页聚合值集合。
    /// <para>
    /// 聚合控件在收集阶段调用 <see cref="Register"/> 登记表达式；列表页的主查询完成后调用
    /// <see cref="Inquire"/> 用同一 criteria 统一求值（一次 SELECT 取全部聚合）。
    /// 表格行内延迟创建的控件可能在求值之后才出现，此时 <see cref="TryGetValue"/> 会按表达式补算，
    /// 每个表达式最多查询一次。
    /// </para>
    /// <para>
    /// 关于 Libra 的 ExclusiveConditionName / InclusiveCondition：它们用于让合计忽略页面上某一类
    /// 命名条件、或附加只参与合计的条件。Libra 全库从未设置过这两个属性；Eameta 侧
    /// <c>CriteriaImpl.Clone</c> 尚未实现、也没有按名称移除条件的 API，List 的条件在建 criteria 时
    /// 已一次性加入，因此本期不实现，聚合统一沿用页面当前 criteria。
    /// </para>
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(ConvergeScalars))]
    [GuidAttribute("8a3f5c21-7b4e-4d92-a1c6-5e0f2b7d9c48")]
    public sealed class ConvergeScalars
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>(StringComparer.Ordinal);
        private Func<Expression[], object[]> inquirer;

        /// <summary>
        /// 设置聚合查询执行器（由列表页在 criteria 就绪后设置）。
        /// </summary>
        /// <param name="value"></param>
        internal void SetInquirer(Func<Expression[], object[]> value)
        {
            inquirer = value;
        }

        /// <summary>
        /// 登记一个聚合表达式（按表达式文本去重）。
        /// </summary>
        /// <param name="expression"></param>
        internal void Register(Expression expression)
        {
            if (Expression.IsNullOrEmpty(expression))
            {
                return;
            }

            string key = expression.ToString();
            if (!entries.ContainsKey(key))
            {
                entries.Add(key, new Entry(expression));
            }
        }

        /// <summary>
        /// 统一求值所有尚未求值的聚合表达式。
        /// </summary>
        internal void Inquire()
        {
            List<Entry> pending = null;
            foreach (Entry entry in entries.Values)
            {
                if (!entry.HasValue)
                {
                    pending ??= new List<Entry>();
                    pending.Add(entry);
                }
            }

            Inquire(pending);
        }

        /// <summary>
        /// 获取聚合值；未登记或尚未求值时按需补算。
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        internal bool TryGetValue(Expression expression, out object value)
        {
            value = null;
            if (Expression.IsNullOrEmpty(expression))
            {
                return false;
            }

            string key = expression.ToString();
            if (!entries.TryGetValue(key, out Entry entry))
            {
                entry = new Entry(expression);
                entries.Add(key, entry);
            }

            if (!entry.HasValue)
            {
                Inquire(new List<Entry> { entry });
            }

            value = entry.Value;
            return entry.HasValue;
        }

        /// <summary>
        /// 执行聚合查询。查询失败时记录日志并留空，避免合计配置错误导致整张列表打不开。
        /// </summary>
        /// <param name="pending"></param>
        private void Inquire(IList<Entry> pending)
        {
            if (pending == null || pending.Count == 0)
            {
                return;
            }

            Func<Expression[], object[]> currentInquirer = inquirer;
            if (currentInquirer == null)
            {
                return;
            }

            Expression[] expressions = new Expression[pending.Count];
            for (int i = 0; i < pending.Count; i++)
            {
                expressions[i] = pending[i].Expression;
            }

            try
            {
                object[] values = currentInquirer(expressions);
                if (values == null)
                {
                    return;
                }

                int count = Math.Min(pending.Count, values.Length);
                for (int i = 0; i < count; i++)
                {
                    pending[i].Value = values[i];
                    pending[i].HasValue = true;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"求值页面聚合失败：{CUtil.Join(GetExpressionTexts(pending), ", ")}。", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pending"></param>
        /// <returns></returns>
        private static string[] GetExpressionTexts(IList<Entry> pending)
        {
            string[] texts = new string[pending.Count];
            for (int i = 0; i < pending.Count; i++)
            {
                texts[i] = pending[i].Expression.ToString();
            }
            return texts;
        }

        /// <summary>
        /// 聚合表达式及其结果。
        /// </summary>
        private sealed class Entry
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="expression"></param>
            public Entry(Expression expression)
            {
                Expression = expression;
            }

            /// <summary>
            /// 聚合表达式
            /// </summary>
            public Expression Expression
            {
                get;
            }

            /// <summary>
            /// 是否已求值（结果可能为 null）
            /// </summary>
            public bool HasValue
            {
                get;
                set;
            }

            /// <summary>
            /// 聚合值
            /// </summary>
            public object Value
            {
                get;
                set;
            }
        }
    }
}
