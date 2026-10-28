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