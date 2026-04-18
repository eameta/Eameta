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
