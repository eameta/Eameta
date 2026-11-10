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
using Ea.Data.SqlCommand;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 生成"带关联的批量更新"语句所需的全部信息。
    /// 各种数据库的语法差异统一由 <see cref="AbstractDriver.BuildUpdateFromSqlString"/> 吸收。
    /// </summary>
    public sealed class UpdateFromContext
    {
        /// <summary>
        /// 目标表物理名
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// 目标表别名（UPDATE 后面那个）；为空时使用 <see cref="TableName"/>
        /// </summary>
        public string TableAlias { get; set; }

        /// <summary>
        /// 目标表主键列名；无主键时为空（部分数据库的实现需要它把结果行映射回目标行）
        /// </summary>
        public string KeyColumnName { get; set; }

        /// <summary>
        /// 待更新列（列名 + 取值表达式，与来源查询的选择项一一对应）
        /// </summary>
        public IList<UpdateFromColumn> Columns { get; set; } = new List<UpdateFromColumn>();

        /// <summary>
        /// 来源查询的 FROM / JOIN / WHERE 部分（不含 SELECT 关键字）。
        /// 非空表示"带关联"的批量更新；为空表示无关联的简化更新（此时使用 <see cref="WherePart"/>）。
        /// </summary>
        public SqlString FromPart { get; set; }

        /// <summary>
        /// 无 FROM 的简化更新模式下，附在 SET 之后的 WHERE 片段。
        /// </summary>
        public SqlString WherePart { get; set; }

        /// <summary>
        /// 需要随更新返回的列名（RETURNING / OUTPUT）；为空表示不需要
        /// </summary>
        public string[] ReturnFieldNames { get; set; }

        /// <summary>
        /// 是否带关联（即 <see cref="FromPart"/> 是否有效）
        /// </summary>
        public bool HasJoinPart
        {
            get { return this.FromPart != null; }
        }
    }
}
