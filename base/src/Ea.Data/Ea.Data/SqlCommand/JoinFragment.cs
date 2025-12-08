using System;
using Ea.Data.Expressive;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// JOIN语句片段
    /// </summary>
    public abstract class JoinFragment
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="tableName"></param>
        /// <param name="alias"></param>
        /// <param name="condition"></param>
        public abstract void AddJoin( JoinType joinType, string tableName, string alias, SqlString condition );

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="inbuiltSqlString"></param>
        /// <param name="alias"></param>
        /// <param name="condition"></param>
        public abstract void AddJoin( JoinType joinType, SqlString inbuiltSqlString, string alias, SqlString condition );

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        public abstract void AddJoin( SqlString sqlString );

        /// <summary>
        /// 
        /// </summary>
        public abstract SqlString ToFromFragmentString { get; }
    }
}