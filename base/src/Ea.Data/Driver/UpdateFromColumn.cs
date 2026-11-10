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
using Ea.Data.SqlCommand;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 带关联的批量更新中的"待更新列"：物理列名 + 取值表达式。
    /// </summary>
    public sealed class UpdateFromColumn
    {
        /// <summary>
        /// 创建 <see cref="UpdateFromColumn"/> 对象。
        /// </summary>
        public UpdateFromColumn()
        {
        }

        /// <summary>
        /// 创建 <see cref="UpdateFromColumn"/> 对象。
        /// </summary>
        /// <param name="columnName">目标表的物理列名</param>
        /// <param name="expression">取值表达式（来源查询的某个选择项）</param>
        public UpdateFromColumn(string columnName, SqlString expression)
        {
            this.ColumnName = columnName;
            this.Expression = expression;
        }

        /// <summary>
        /// 目标表的物理列名
        /// </summary>
        public string ColumnName { get; set; }

        /// <summary>
        /// 取值表达式（来源查询的某个选择项）
        /// </summary>
        public SqlString Expression { get; set; }
    }
}
