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
    /// 打印数据形态
    /// </summary>
    public enum PrintDataSource
    {
        /// <summary>
        /// 单条：以一条数据（单据）为打印对象
        /// </summary>
        Single,

        /// <summary>
        /// 批量：以多条数据（列表）为打印对象，可多页连打
        /// </summary>
        Batch
    }
}
