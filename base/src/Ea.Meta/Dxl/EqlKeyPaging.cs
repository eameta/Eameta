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

using Ea.Data;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Dxl
{
    /// <summary>
    /// 查询标识型分页参数
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ab877603-01b4-4034-9baa-3b8df9a78a92")] //037687abb40134409baa3b8df9a78a92
    public sealed class EqlKeyPaging: EqlPaging
    {
        /// <summary>
        /// 下一记录的标识
        /// </summary>
        public string Next
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Limit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="eqr"></param>
        /// <returns></returns>
        protected override IList<Edata> ProcessImpl(IRunningContext runningContext, ICriteria criteria, Action<IDao, ICriteria> viewCriteriaCreated, Eqr eqr)
        {
            // 可以在操作上明确关键字段，用关键字段来分页
            // 默认按Id逆序，这样查询的结果稳定
            int limit = Math.Min(Math.Max(1, Limit), MAX_LIMIT);

            Entity entity = runningContext.Service<IEntityService>().Get(criteria.EntityName);
            criteria.ClearOrder();
            if (entity.HasIdField)
            {
                // 按Id逆序
                criteria.AddOrder(Order.Desc(entity.IdFieldName));
            }
            if (!String.IsNullOrEmpty(Next))
            {
                Comb key = Plain.DeserializeComb(Next);
                criteria.Add(new LeExpression(VariableName.CreateVariable(entity.IdFieldName), new CombExpression(key)));
            }
            criteria.SetMaxResults(limit + 1);

            List<Edata> results = criteria.List(viewCriteriaCreated);
            if (results.Count > limit)
            {
                eqr.HasNext = true;
                eqr.NextKey = Plain.Serialize(results[results.Count - 1].Id);
                results.RemoveAt(results.Count - 1);
            }
            else
            {
                eqr.HasNext = false;
                eqr.NextKey = null;
            }
            eqr.Count = results.Count;

            return results;
        }
    }
}
