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
    /// 查询页码型分页参数
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ac877603-6b1a-4f95-83b4-10a9a4a8ffbf")] //037687ac1a6b954f83b410a9a4a8ffbf
    public sealed class EqlNumberPaging: EqlPaging
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int Number
        {
            get;
            set;
        }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int Size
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
            int pageIndex = Math.Max(1, Number) - 1;
            int pageSize = Math.Min(Math.Max(1, Size), MAX_LIMIT);

            if (eqr.Total == 0)
            {
                // 查询结果为空
                eqr.Count = 0;
                eqr.PageNumber = 1;
                eqr.HasNext = false;
                return new List<Edata>();
            }

            List<Edata> results;

            // 不计算总记录，也无发计算精确页码
            if (eqr.Total < 0)
            {
                criteria.SetFirstResult(pageIndex * pageSize)
                    .SetMaxResults(pageSize + 1);
                results = criteria.List();
                eqr.Count = results.Count;
                eqr.PageNumber = pageIndex + 1;

                if (results.Count == pageSize)
                {
                    // 最后一页
                    eqr.HasNext = false;
                    return results;
                }

                // 还有下一页
                results.RemoveAt(pageSize);
                eqr.HasNext = true;
                return results;
            }

            PagingInfo pagingInfo = new PagingInfo(pageSize, pageIndex, eqr.Total);
            criteria.SetFirstResult(pagingInfo.FirstItemIndex)
                .SetMaxResults(pageSize);
            results = criteria.List(viewCriteriaCreated);
            eqr.Count = results.Count;
            eqr.PageNumber = pagingInfo.Number;
            eqr.HasNext = !pagingInfo.IsLastPage;
            return results;
        }
    }
}
