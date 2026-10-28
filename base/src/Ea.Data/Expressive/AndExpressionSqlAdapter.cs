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
using System.Text;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof( AndExpression ) )]
    sealed class AndExpressionSqlAdapter: AbstractExpressionSqlAdapter
    {
        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override DataType GetDataType( IDaoFactory factory, ICriteria criteria, Expression expression )
        {
            return BooleanType.Default;
        }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override SqlString ToSqlString( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
            AndExpression and = (AndExpression)expression;

            SqlStringBuilder builder = new SqlStringBuilder(5);

            SqlString left = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, and.Left),
                right = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, and.Right);

            // 判断左右是否为空，避免出现错误语法
            if (left.IsEmpty)
            {
                return right;
            }
            else if (right.IsEmpty)
            {
                return left;
            }

            if (and.Left is AndExpression)
            {
                // 简化括号，避免多余的括号
                builder.Add(left);
            }
            else
            {
                builder.Add(SqlString.OpenParen).Add(left).Add(SqlString.ClosedParen);
            }

            builder.Add(SqlString.WHITESPACE).Add("AND").Add(SqlString.WHITESPACE);

            if (and.Right is AndExpression)
            {
                // 简化括号，避免多余的括号
                builder.Add(right);
            }
            else
            {
                builder.Add(SqlString.OpenParen).Add(right).Add(SqlString.ClosedParen);
            }
            return builder.ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override ICollection<TypedValue> GetTypedValues( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
            AndExpression and = (AndExpression)expression;

            List<TypedValue> results = new List<TypedValue>();
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, and.Left));
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, and.Right));

            return results;
        }
    }
}
