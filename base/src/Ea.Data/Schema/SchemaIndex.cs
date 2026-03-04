using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SchemaIndex
    {
        /// <summary>
        /// 表名
        /// </summary>
        public string TableName
        {
            get;
            set;
        }

        /// <summary>
        /// 索引名
        /// </summary>
        public string IndexName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否唯一
        /// </summary>
        public bool IsUnique
        {
            get;
            set;
        }

        /// <summary>
        /// 是否主键
        /// </summary>
        public bool PrimaryKey
        {
            get;
            set;
        }
    }
}
