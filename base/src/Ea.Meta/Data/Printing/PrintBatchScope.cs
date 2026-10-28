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

namespace Ea.Data.Printing
{
    /// <summary>
    /// 批量打印的数据范围
    /// </summary>
    public enum PrintBatchScope
    {
        /// <summary>
        /// 仅打印用户勾选的行
        /// </summary>
        Selected,

        /// <summary>
        /// 打印当前页
        /// </summary>
        CurrentPage,

        /// <summary>
        /// 打印全部查询结果（受模板的最大行数限制）
        /// </summary>
        All
    }
}
