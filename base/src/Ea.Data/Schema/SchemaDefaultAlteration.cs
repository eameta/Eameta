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

namespace Ea.Data.Schema
{
    /// <summary>
    /// 字段的默认值有变化（数据库中的列默认值与字段定义不一致）
    /// </summary>
    sealed class SchemaDefaultAlteration
    {
        private readonly EntityField field;
        private readonly string expectedValue;
        private readonly string brief;

        /// <summary>
        /// 字段的默认值有变化
        /// </summary>
        /// <param name="field"></param>
        /// <param name="expectedValue">期望的默认值 SQL</param>
        /// <param name="brief"></param>
        public SchemaDefaultAlteration(EntityField field, string expectedValue, string brief)
        {
            this.field = field;
            this.expectedValue = expectedValue;
            this.brief = brief;
        }

        /// <summary>
        /// 字段
        /// </summary>
        public EntityField Field
        {
            get { return field; }
        }

        /// <summary>
        /// 期望的默认值 SQL
        /// </summary>
        public string ExpectedValue
        {
            get { return expectedValue; }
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
