using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 字段唯一约束删除
    /// </summary>
    sealed class SchemaUniqueDeletion
    {
        private readonly string name;
        private readonly string brief;

        /// <summary>
        /// 字段唯一约束删除
        /// </summary>
        /// <param name="name"></param>
        /// <param name="brief"></param>
        public SchemaUniqueDeletion(string name, string brief)
        {
            this.name = name;
            this.brief = brief;
        }

        /// <summary>
        /// 约束名
        /// </summary>
        public string Name
        {
            get { return name; }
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
