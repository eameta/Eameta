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
using Ea.Data.Graphic;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承闭包增量维护
    /// </summary>
    public sealed class RoleInheritClosureService
    {
        /// <summary>
        /// 闭包行数上限，超过后退回全量重算
        /// </summary>
        public const int MAX_CLOSURE_ROWS = 100000;

        /// <summary>
        /// 仅对新增边补闭包；存在删除边或闭包过大时返回 false，由调用方回退全量
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="changes"></param>
        /// <param name="inserted"></param>
        /// <returns></returns>
        public bool TryAddEdges(IRunningContext runningContext, IEnumerable<RoleInheritEdgeChange> changes, out int inserted)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            inserted = 0;

            List<RoleInheritEdgeChange> adds = (changes ?? Enumerable.Empty<RoleInheritEdgeChange>())
                .Where(item => item != null && item.IsAdd && !item.From.IsEmpty && !item.To.IsEmpty)
                .ToList();
            if (adds.Count == 0)
            {
                return true;
            }

            if (!BentitySpec.TryGetValid<RoleInheritBentitySpec>(runningContext, out RoleInheritBentitySpec specification))
            {
                return false;
            }

            IDao dao = runningContext.Actuator<IDao>();
            List<Edata> existing = dao.CreateCriteria(specification.EntityName).List();
            if (existing.Count == 0 || existing.Count > MAX_CLOSURE_ROWS)
            {
                return false;
            }

            List<KeyValuePair<DataKey, DataKey>> existingPairs = new List<KeyValuePair<DataKey, DataKey>>();
            foreach (Edata row in existing)
            {
                DataKey from = row.GetDataKey(specification.FromBfield.EntityBicite);
                DataKey to = row.GetDataKey(specification.ToBfield.EntityBicite);
                if (!from.IsEmpty && !to.IsEmpty)
                {
                    existingPairs.Add(new KeyValuePair<DataKey, DataKey>(from, to));
                }
            }

            List<KeyValuePair<DataKey, DataKey>> additions = CalculateAdditions(existingPairs, adds);
            EdataTable table = new EdataTable(specification.Bentity.Entity);
            foreach (KeyValuePair<DataKey, DataKey> pair in additions)
            {
                Edata data = specification.Bentity.CreateNew(runningContext);
                data.SetDataKey(specification.FromBfield.EntityBicite, pair.Key);
                data.SetDataKey(specification.ToBfield.EntityBicite, pair.Value);
                table.Add(data);
            }

            if (table.Count > 0)
            {
                dao.Insert(table);
            }
            inserted = additions.Count;
            return true;
        }

        /// <summary>
        /// 删除边后重判闭包：按当前直接关系重算闭包，只写入差异（不整表清空）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="changes"></param>
        /// <param name="removed"></param>
        /// <param name="inserted"></param>
        /// <returns></returns>
        public bool TryRemoveEdges(IRunningContext runningContext, IEnumerable<RoleInheritEdgeChange> changes, out int removed, out int inserted)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            removed = 0;
            inserted = 0;

            if (!BentitySpec.TryGetValid<RoleInheritBentitySpec>(runningContext, out RoleInheritBentitySpec specification))
            {
                return false;
            }

            IDao dao = runningContext.Actuator<IDao>();
            List<Edata> existingRows = dao.CreateCriteria(specification.EntityName).List();
            if (existingRows.Count == 0 || existingRows.Count > MAX_CLOSURE_ROWS)
            {
                return false;
            }

            Dictionary<string, KeyValuePair<DataKey, DataKey>> existing = new Dictionary<string, KeyValuePair<DataKey, DataKey>>();
            Dictionary<string, KeyValuePair<DataKey, DataKey>> expected = new Dictionary<string, KeyValuePair<DataKey, DataKey>>();
            foreach (Edata row in existingRows)
            {
                DataKey from = row.GetDataKey(specification.FromBfield.EntityBicite);
                DataKey to = row.GetDataKey(specification.ToBfield.EntityBicite);
                if (from.IsEmpty || to.IsEmpty)
                {
                    continue;
                }
                string key = PairKey(from, to);
                KeyValuePair<DataKey, DataKey> pair = new KeyValuePair<DataKey, DataKey>(from, to);
                existing[key] = pair;
                if (from == to)
                {
                    expected[key] = pair;
                }
            }

            Reachability<DataKey> reachability = new Reachability<DataKey>();
            foreach (RoleInheritItem item in specification.Items)
            {
                RoleInheritCalculator.AddTo(dao, reachability, item);
            }
            reachability.Calculate();
            foreach (KeyValuePair<DataKey, DataKey> vector in reachability.GetVectors())
            {
                if (!vector.Key.IsEmpty && !vector.Value.IsEmpty)
                {
                    expected[PairKey(vector.Key, vector.Value)] = vector;
                }
            }

            foreach (KeyValuePair<string, KeyValuePair<DataKey, DataKey>> item in existing)
            {
                if (expected.ContainsKey(item.Key))
                {
                    continue;
                }
                DataKey from = item.Value.Key;
                DataKey to = item.Value.Value;
                dao.CreateCriteria(specification.EntityName)
                    .Add(specification.FromBfield.EntityBicite.BuildEq(from))
                    .Add(specification.ToBfield.EntityBicite.BuildEq(to))
                    .Delete();
                removed++;
            }

            EdataTable table = new EdataTable(specification.Bentity.Entity);
            foreach (KeyValuePair<string, KeyValuePair<DataKey, DataKey>> item in expected)
            {
                if (existing.ContainsKey(item.Key))
                {
                    continue;
                }
                Edata data = specification.Bentity.CreateNew(runningContext);
                data.SetDataKey(specification.FromBfield.EntityBicite, item.Value.Key);
                data.SetDataKey(specification.ToBfield.EntityBicite, item.Value.Value);
                table.Add(data);
                inserted++;
            }
            if (table.Count > 0)
            {
                dao.Insert(table);
            }
            return true;
        }

        /// <summary>
        /// 纯逻辑计算新增闭包对：对每条新增边补 Pred(from) × Succ(to)，并补自身关系
        /// </summary>
        /// <param name="existingPairs"></param>
        /// <param name="changes"></param>
        /// <returns></returns>
        public static List<KeyValuePair<DataKey, DataKey>> CalculateAdditions(
            IEnumerable<KeyValuePair<DataKey, DataKey>> existingPairs,
            IEnumerable<RoleInheritEdgeChange> changes)
        {
            HashSet<string> pairs = new HashSet<string>();
            Dictionary<DataKey, HashSet<DataKey>> predecessors = new Dictionary<DataKey, HashSet<DataKey>>();
            Dictionary<DataKey, HashSet<DataKey>> successors = new Dictionary<DataKey, HashSet<DataKey>>();
            foreach (KeyValuePair<DataKey, DataKey> pair in existingPairs ?? Enumerable.Empty<KeyValuePair<DataKey, DataKey>>())
            {
                if (pair.Key.IsEmpty || pair.Value.IsEmpty)
                {
                    continue;
                }
                pairs.Add(PairKey(pair.Key, pair.Value));
                AddToMap(predecessors, pair.Value, pair.Key);
                AddToMap(successors, pair.Key, pair.Value);
            }

            List<KeyValuePair<DataKey, DataKey>> result = new List<KeyValuePair<DataKey, DataKey>>();
            foreach (RoleInheritEdgeChange change in changes ?? Enumerable.Empty<RoleInheritEdgeChange>())
            {
                if (change == null || !change.IsAdd || change.From.IsEmpty || change.To.IsEmpty)
                {
                    continue;
                }

                foreach (DataKey self in new[] { change.From, change.To })
                {
                    if (pairs.Add(PairKey(self, self)))
                    {
                        result.Add(new KeyValuePair<DataKey, DataKey>(self, self));
                        AddToMap(predecessors, self, self);
                        AddToMap(successors, self, self);
                    }
                }

                HashSet<DataKey> pred = new HashSet<DataKey>(GetMap(predecessors, change.From)) { change.From };
                HashSet<DataKey> succ = new HashSet<DataKey>(GetMap(successors, change.To)) { change.To };
                foreach (DataKey from in pred)
                {
                    foreach (DataKey to in succ)
                    {
                        if (!pairs.Add(PairKey(from, to)))
                        {
                            continue;
                        }

                        result.Add(new KeyValuePair<DataKey, DataKey>(from, to));
                        AddToMap(predecessors, to, from);
                        AddToMap(successors, from, to);
                    }
                }
            }
            return result;
        }

        private static string PairKey(DataKey from, DataKey to)
        {
            return Plain.Serialize(from) + "|" + Plain.Serialize(to);
        }

        private static void AddToMap(Dictionary<DataKey, HashSet<DataKey>> map, DataKey key, DataKey value)
        {
            if (!map.TryGetValue(key, out HashSet<DataKey> values))
            {
                values = new HashSet<DataKey>();
                map[key] = values;
            }
            values.Add(value);
        }

        private static HashSet<DataKey> GetMap(Dictionary<DataKey, HashSet<DataKey>> map, DataKey key)
        {
            return map.TryGetValue(key, out HashSet<DataKey> values) ? values : new HashSet<DataKey>();
        }
    }
}
