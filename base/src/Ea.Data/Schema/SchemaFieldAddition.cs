using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 字段新增
    /// </summary>
    sealed class SchemaFieldAddition
    {
        private readonly EntityField field;
        private readonly string brief;

        /// <summary>
        /// 字段新增
        /// </summary>
        /// <param name="field"></param>
        /// <param name="brief"></param>
        public SchemaFieldAddition(EntityField field, string brief)
        {
            this.field = field;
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
        /// 说明
        /// </summary>
        public string Brief
        {
            get { return brief; }
        }
    }
}
