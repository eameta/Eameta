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
    /// 查询偏移型分页参数
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ac877603-038e-4e5b-be2e-7bb49d951ea1")] //037687ac8e035b4ebe2e7bb49d951ea1
    public sealed class EqlOffsetPaging: EqlPaging
    {
        /// <summary>
        /// 偏移数（即跳过多少条记录）
        /// </summary>
        public int Offset
        {
            get;
            set;
        }

        /// <summary>
        /// 返回记录数上限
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
            int maxResults = Math.Min(Math.Max(1, Limit), MAX_LIMIT);
            criteria.SetFirstResult(Math.Max(Offset, 0))
                // 多查询一条记录，可用于快速判断是否有下一页
                .SetMaxResults(maxResults + 1);
            List<Edata> results = criteria.List(viewCriteriaCreated);
            if (results.Count > maxResults)
            {
                results.RemoveAt(maxResults);
                eqr.HasNext = true;
            }
            eqr.Count = results.Count;
            return results;
        }
    }
}
