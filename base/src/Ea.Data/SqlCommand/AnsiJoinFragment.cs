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
using Ea.Data.Expressive;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AnsiJoinFragment : JoinFragment
    {
        private readonly SqlStringBuilder buffer = new SqlStringBuilder();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="tableName"></param>
        /// <param name="alias"></param>
        /// <param name="condition"></param>
        public override void AddJoin(JoinType joinType, string tableName, string alias, SqlString condition)
        {
            AddJoinType(joinType);
            buffer.Add(SqlString.WHITESPACE).Add(new DbObjectName(tableName));
            AddAsAlias(alias);
            AddCondition(condition);
        }

        /// <summary>
        /// 
        /// </summary>
        public override SqlString ToFromFragmentString
        {
            get { return buffer.ToSqlString(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinType"></param>
        /// <param name="inbuiltSqlString"></param>
        /// <param name="alias"></param>
        /// <param name="condition"></param>
        public override void AddJoin(JoinType joinType, SqlString inbuiltSqlString, string alias, SqlString condition)
        {
            AddJoinType(joinType);

            buffer.Add(" (");
            buffer.Add(inbuiltSqlString);
            buffer.Add(")");

            AddAsAlias(alias);
            AddCondition(condition);
        }

        /// <summary>
        /// 加入AS alias子句
        /// </summary>
        /// <param name="alias"></param>
        private void AddAsAlias(string alias)
        {
            buffer.Add(" AS ");
            buffer.Add(alias);
        }

        /// <summary>
        /// 加入条件
        /// </summary>
        /// <param name="condition"></param>
        private void AddCondition(SqlString condition)
        {
            buffer.Add(" ON ");
            buffer.Add(condition);
        }

        /// <summary>
        /// 加入连接关键字
        /// </summary>
        /// <param name="joinType"></param>
        private void AddJoinType(JoinType joinType)
        {
            switch (joinType)
            {
                case JoinType.InnerJoin:
                    buffer.Add("\r\nINNER JOIN");
                    break;

                case JoinType.LeftOuterJoin:
                    buffer.Add("\r\nLEFT OUTER JOIN");
                    break;

                case JoinType.RightOuterJoin:
                    buffer.Add("\r\nRIGHT OUTER JOIN");
                    break;

                case JoinType.FullJoin:
                    buffer.Add("\r\nFULL OUTER JOIN");
                    break;

                default:
                    throw new NotSupportedException(joinType.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        public override void AddJoin(SqlString sqlString)
        {
            buffer.Add(sqlString);
        }
    }
}