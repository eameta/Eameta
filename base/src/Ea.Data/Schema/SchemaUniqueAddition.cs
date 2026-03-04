using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 字段唯一约束新增
    /// </summary>
    sealed class SchemaUniqueAddition
    {
        /// <summary>
        /// 字段唯一约束新增
        /// </summary>
        /// <param name="name"></param>
        /// <param name="fieldNames"></param>
        /// <param name="entityName"></param>
        /// <param name="brief"></param>
        public SchemaUniqueAddition(string name, IList<string> fieldNames, string entityName, string brief)
        {
            Name = name;
            FieldNames = fieldNames;
            EntityName = entityName;
            Brief = brief;
        }

        /// <summary>
        /// 唯一约束名
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<string> FieldNames
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
        }

        /// <summary>
        /// 说明
        /// </summary>
        public string Brief
        {
            get;
        }
    }
}
