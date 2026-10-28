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

using Ea.Data.Engine;
using Ea.Data.SqlCommand;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    internal static class OrderSqlUtil
    {
        /// <summary>
        ///  将排序表达式转换为查询字符串
        /// </summary>
        /// <param name="order"></param>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="sqlOptions"></param>
        /// <returns></returns>
        internal static SqlString ToSqlString(Order order, IDaoFactory factory, CriteriaImpl criteria, SqlOptions sqlOptions)
        {
            SqlString sqlString;
            if (criteria.ReduceEvaluated)
            {
                sqlString = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, sqlOptions, order.ReduceEvaluated);
            }
            else
            {
                sqlString = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, sqlOptions, order.Expression);
            }

            if (sqlString.IsEmpty)
            {
                return sqlString;
            }

            return new SqlStringBuilder()
                .Add(sqlString)
                .Add(order.Ascending ? Order.WHITESPACE_ASC : Order.WHITESPACE_DESC)
                .ToSqlString();
        }
    }
}
