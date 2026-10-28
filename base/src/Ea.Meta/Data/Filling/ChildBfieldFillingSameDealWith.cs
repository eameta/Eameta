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

namespace Ea.Data.Filling
{
    /// <summary>
    /// 重合数据处理方式
    /// </summary>
    public enum ChildBfieldFillingSameDealWith
    {
        /// <summary>
        /// 跳过（即不新增）
        /// </summary>
        Skip,
        /// <summary>
        /// 改写（即重新装填一次）
        /// </summary>
        Modify,
        /// <summary>
        /// 删除并新增（删除旧数据并加入新数据）
        /// </summary>
        DeleteAndAdd
    }
}
