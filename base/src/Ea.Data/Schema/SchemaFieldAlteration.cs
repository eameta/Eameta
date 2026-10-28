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
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 字段有变化，且属于无损转换
    /// </summary>
    sealed class SchemaFieldAlteration
    {
        private readonly EntityField field;
        private readonly string brief;
        private readonly SchemaColumn actualColumn;

        /// <summary>
        /// 字段有变化，且属于无损转换
        /// </summary>
        /// <param name="field"></param>
        /// <param name="brief"></param>
        /// <param name="actualColumn">数据库中该列的实际定义；用于生成需要重述列属性的变更语句（如 MySQL 的 MODIFY COLUMN），可为空</param>
        public SchemaFieldAlteration(EntityField field, string brief, SchemaColumn actualColumn = null)
        {
            this.field = field;
            this.brief = brief;
            this.actualColumn = actualColumn;
        }

        /// <summary>
        /// 字段
        /// </summary>
        public EntityField Field
        {
            get { return field; }
        }

        /// <summary>
        /// 数据库中该列的实际定义（生成变更语句时需要重述列属性，例如 MySQL 的 MODIFY COLUMN）
        /// </summary>
        public SchemaColumn ActualColumn
        {
            get { return actualColumn; }
        }

        /// <summary>
        /// 转换说明
        /// </summary>
        public string Brief
        {
            get { return brief; }
        }
    }
}
