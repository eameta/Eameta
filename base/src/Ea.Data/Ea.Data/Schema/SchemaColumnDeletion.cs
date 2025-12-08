using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SchemaColumnDeletion
    {
        private readonly SchemaColumn column;
        private readonly string brief;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="column"></param>
        /// <param name="brief"></param>
        public SchemaColumnDeletion(SchemaColumn column, string brief)
        {
            this.column = column;
            this.brief = brief;
        }

        /// <summary>
        /// 
        /// </summary>
        public SchemaColumn Column
        {
            get { return column; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Brief
        {
            get { return brief; }
        }
    }
}
