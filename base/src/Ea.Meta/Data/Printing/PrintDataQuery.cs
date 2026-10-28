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
using Ea.Authorization;
using Ea.Data.Operational;
using Ea.Expressive;

namespace Ea.Data.Printing
{
    /// <summary>
    /// 打印取数：按打印操作的取数口径与批量范围取出待打印的数据行。
    /// <para>
    /// 三种取数口径与 <see cref="PrintBatchScope"/> 对应：
    /// 1) 单条（<c>dk</c>）：明细页的打印入口，只取当前这一条并逐条校验数据范围；
    /// 2) 指定集合（<c>keys</c>）：列表页的“勾选行 / 当前页行”，数据标识来自页面（前端能拿到，
    ///    服务端不感知分页），逐条校验数据范围后按传入顺序取数；
    /// 3) 全量（<see cref="PrintBatchScope.All"/>）：服务端按打印操作自己的条件与查询字段重新跑一遍，
    ///    因此天然带上该操作的数据范围与筛选条件，并受操作的最大行数限制。
    /// </para>
    /// <para>
    /// 数据范围一律以传入的打印操作为准（打印不会带出操作看不到的数据）。
    /// </para>
    /// </summary>
    public static class PrintDataQuery
    {
        /// <summary>
        /// 取单条数据（数据标识不属于该表、数据不存在或不在数据范围内时返回空引用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation">打印操作（自己就是取数操作：提供数据范围与可读字段）</param>
        /// <param name="dataKey">数据标识</param>
        /// <returns></returns>
        public static Edata GetSingle(IRunningContext runningContext, AbstractQueryableBentityOperation operation, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(operation), operation);

            if (dataKey.Id.IsEmpty)
            {
                return null;
            }

            Edata data = Inquiry.Get(runningContext, dataKey);
            if (data == null)
            {
                return null;
            }

            // 数据标识必须属于该操作的表（防止跨表取数）
            if (!IsSameEntity(operation, data))
            {
                return null;
            }

            if (!operation.CheckDataRange(runningContext, Principal.Current, data, true))
            {
                return null;
            }

            return data;
        }

        /// <summary>
        /// 按数据标识集合取数（保持传入顺序，去重，逐条校验数据范围）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation">打印操作（取数操作）</param>
        /// <param name="keys">数据标识集合</param>
        /// <param name="maxRows">最大行数（小于等于 0 表示不限制）</param>
        /// <returns></returns>
        public static IList<Edata> ListByKeys(IRunningContext runningContext, AbstractQueryableBentityOperation operation, IEnumerable<DataKey> keys, int maxRows)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(operation), operation);

            List<Edata> results = new List<Edata>();
            if (keys == null)
            {
                return results;
            }

            HashSet<Comb> seen = new HashSet<Comb>();
            foreach (DataKey dataKey in keys)
            {
                if (maxRows > 0 && results.Count >= maxRows)
                {
                    break;
                }

                if (dataKey.Id.IsEmpty || !seen.Add(dataKey.Id))
                {
                    continue;
                }

                Edata data = GetSingle(runningContext, operation, dataKey);
                if (data != null)
                {
                    results.Add(data);
                }
            }

            return results;
        }

        /// <summary>
        /// 取全部数据（按打印操作的数据范围与查询字段重新查询，受最大行数限制）。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity">操作归属的表</param>
        /// <param name="operation">打印操作（为空引用时不做数据范围与查询字段处理）</param>
        /// <param name="maxRows">最大行数（小于等于 0 表示不限制）</param>
        /// <returns></returns>
        public static IList<Edata> ListAll(IRunningContext runningContext, Bentity bentity, AbstractQueryableBentityOperation operation, int maxRows)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bentity), bentity);

            ExpressionResource expressionResource = new ExpressionResource(bentity.ExpressionResource);
            expressionResource.Queriables.Set(bentity.SourcePrefix);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionResource, false);
            criteria.DistinctIfRadiant(true);

            if (operation != null)
            {
                // 数据范围与筛选条件
                operation.ProcessCriteria(runningContext, Principal.Current, criteria, false);
                // 查询字段（查询字段之外的列不会被取回）
                operation.ProcessQuery(runningContext, criteria);
            }

            // 批量打印的兜底上限，防止把整表打到打印机
            if (maxRows > 0)
            {
                criteria.SetMaxResults(maxRows);
            }

            return criteria.List();
        }

        /// <summary>
        /// 数据是否属于该操作的表
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private static bool IsSameEntity(BentityOperation operation, Edata data)
        {
            Bentity bentity = operation.Bentity;
            return bentity == null || bentity.Entity.Sn == data.EntitySn;
        }
    }
}
