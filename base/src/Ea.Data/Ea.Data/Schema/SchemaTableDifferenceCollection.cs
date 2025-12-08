using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SchemaTableDifferenceCollection: IEnumerable<SchemaTableDifference>
    {
        private readonly Dictionary<string, SchemaTableDifference> tableNames = new Dictionary<string,SchemaTableDifference>();
        private readonly Dictionary<string, SchemaTableDifference> entityNames = new Dictionary<string,SchemaTableDifference>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return tableNames.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tsd"></param>
        internal void Add( SchemaTableDifference tsd )
        {
            Debug.Assert( tsd != null );
            tableNames.Add( tsd.TableName, tsd );
            entityNames.Add( tsd.EntityName, tsd );
        }

        #region IEnumerable<SchemaTableDifference> 成员

        IEnumerator<SchemaTableDifference> IEnumerable<SchemaTableDifference>.GetEnumerator()
        {
            return tableNames.Values.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return tableNames.Values.GetEnumerator();
        }

        #endregion
    }
}
