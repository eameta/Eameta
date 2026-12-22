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
using System.Linq;
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承变动的影响范围
    /// </summary>
    public sealed class RoleInheritImpact
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="affectedRoles">受影响角色集合</param>
        /// <param name="isFull">是否建议退化为全量重算</param>
        public RoleInheritImpact(IReadOnlyCollection<DataKey> affectedRoles, bool isFull)
        {
            AffectedRoles = affectedRoles ?? Array.Empty<DataKey>();
            IsFull = isFull;
        }

        /// <summary>
        /// 受影响角色集合（含变动角色本身）
        /// </summary>
        public IReadOnlyCollection<DataKey> AffectedRoles { get; }

        /// <summary>
        /// 是否建议退化为全量重算
        /// </summary>
        public bool IsFull { get; }
    }

    /// <summary>
    /// 角色继承影响分析：按旧闭包计算 Pred(from) ∪ Succ(to)，得到需要失效的角色集合
    /// </summary>
    public sealed class RoleInheritImpactAnalyzer
    {
        /// <summary>
        /// 默认的受影响角色上限；超过时建议全量重算
        /// </summary>
        public const int DEFAULT_MAX_AFFECTED_ROLES = 2000;

        /// <summary>
        /// 分析变动角色在旧闭包中的影响范围
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="changedRoles">变动的角色集合（修改前/后的 from/to 并集）</param>
        /// <param name="maxAffectedRoles">受影响角色上限</param>
        /// <returns></returns>
        public RoleInheritImpact Analyze(IRunningContext runningContext, IEnumerable<DataKey> changedRoles, int maxAffectedRoles = DEFAULT_MAX_AFFECTED_ROLES)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            List<DataKey> nodes = changedRoles?
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToList() ?? new List<DataKey>();
            if (nodes.Count == 0)
            {
                return new RoleInheritImpact(Array.Empty<DataKey>(), false);
            }

            if (!BentitySpec.TryGetValid<RoleInheritBentitySpec>(runningContext, out RoleInheritBentitySpec specification))
            {
                // 规格未配置时无法判断影响范围，交给调用方退化全量。
                return new RoleInheritImpact(nodes, true);
            }

            HashSet<DataKey> affected = new HashSet<DataKey>();
            foreach (DataKey node in nodes)
            {
                affected.Add(node);
                foreach (DataKey predecessor in QueryRelated(runningContext, specification, node, true))
                {
                    affected.Add(predecessor);
                }
                foreach (DataKey successor in QueryRelated(runningContext, specification, node, false))
                {
                    affected.Add(successor);
                }
            }

            bool isFull = affected.Count > maxAffectedRoles;
            return new RoleInheritImpact(affected.ToArray(), isFull);
        }

        /// <summary>
        /// 纯逻辑版本：从闭包边集合计算受影响角色，便于不连数据库的单元测试
        /// </summary>
        /// <param name="closureEdges">闭包边集合（From → To）</param>
        /// <param name="changedRoles">变动的角色集合</param>
        /// <param name="maxAffectedRoles">受影响角色上限</param>
        /// <returns></returns>
        public static RoleInheritImpact CollectAffectedRoles(IEnumerable<KeyValuePair<DataKey, DataKey>> closureEdges, IEnumerable<DataKey> changedRoles, int maxAffectedRoles = DEFAULT_MAX_AFFECTED_ROLES)
        {
            List<KeyValuePair<DataKey, DataKey>> edges = closureEdges?
                .Where(item => !item.Key.IsEmpty && !item.Value.IsEmpty)
                .ToList() ?? new List<KeyValuePair<DataKey, DataKey>>();
            List<DataKey> nodes = changedRoles?
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToList() ?? new List<DataKey>();
            if (nodes.Count == 0)
            {
                return new RoleInheritImpact(Array.Empty<DataKey>(), false);
            }

            HashSet<DataKey> affected = new HashSet<DataKey>();
            foreach (DataKey node in nodes)
            {
                affected.Add(node);
                foreach (KeyValuePair<DataKey, DataKey> edge in edges)
                {
                    // 闭包表已展开：To == node 的行就是 node 的前驱；From == node 的行就是后继。
                    if (edge.Value == node)
                    {
                        affected.Add(edge.Key);
                    }
                    if (edge.Key == node)
                    {
                        affected.Add(edge.Value);
                    }
                }
            }

            bool isFull = affected.Count > maxAffectedRoles;
            return new RoleInheritImpact(affected.ToArray(), isFull);
        }

        /// <summary>
        /// 查询角色继承表中与指定角色直接相关的闭包行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="specification"></param>
        /// <param name="roleKey"></param>
        /// <param name="predecessors">true 查前驱（To = roleKey），false 查后继（From = roleKey）</param>
        /// <returns></returns>
        private static IEnumerable<DataKey> QueryRelated(IRunningContext runningContext, RoleInheritBentitySpec specification, DataKey roleKey, bool predecessors)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(specification.EntityName);
            if (predecessors)
            {
                criteria.Add(specification.ToBfield.EntityBicite.BuildEq(roleKey));
            }
            else
            {
                criteria.Add(specification.FromBfield.EntityBicite.BuildEq(roleKey));
            }

            foreach (Edata data in criteria.List())
            {
                DataKey related = data.GetDataKey(predecessors ? specification.FromBfield.EntityBicite : specification.ToBfield.EntityBicite);
                if (!related.IsEmpty)
                {
                    yield return related;
                }
            }
        }
    }
}
