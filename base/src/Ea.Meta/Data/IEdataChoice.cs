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
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 批量数据选择结果接口
    /// </summary>
    [TypeAbbreviation(nameof(IEdataChoice))]
    public interface IEdataChoice
    {
        /// <summary>
        /// 实体名
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IList<Comb> GetResult(IRunningContext runningContext);

        /// <summary>
        /// 获取用于获取结果的查询接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        ICriteria GetCriteria(IRunningContext runningContext);

    }
}
