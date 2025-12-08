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

        /// <summary>
        /// 字段有变化，且属于无损转换
        /// </summary>
        /// <param name="field"></param>
        /// <param name="brief"></param>
        public SchemaFieldAlteration(EntityField field, string brief)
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
        /// 转换说明
        /// </summary>
        public string Brief
        {
            get { return brief; }
        }
    }
}
