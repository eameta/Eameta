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
    [ExpressionSqlAdapter( typeof( InExpression ) )]
    sealed class InExpressionSqlAdapter : AbstractExpressionSqlAdapter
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
        protected override SqlString ToSqlString(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            InExpression inExpression = (InExpression)expression;

            if (inExpression.Children.Count == 1)
            {
                // 空成员 in ()其实是错误的，所以用1=0来替代
                return new SqlString("1=0");
            }

            SqlStringBuilder builder = new SqlStringBuilder(8)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, inExpression.Left))
                .Add(SqlString.WHITESPACE)
                .Add("IN")
                .Add(SqlString.OpenParen);

            bool first = true;
            bool secondary = true;
            foreach (Expression child in inExpression.Children)
            {
                if (first)
                {
                    // 跳过第一个
                    first = false;
                    continue;
                }
                
                if (secondary)
                {
                    secondary = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }
                builder.Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, child));
            }
            builder.Add(SqlString.ClosedParen);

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
            InExpression inExpression = (InExpression)expression;

            List<TypedValue> results = new List<TypedValue>();
            results.AddRange( ExpressionSqlAdapterManager.GetTypedValues( factory, criteria, options, inExpression.Left ) );
            bool first = true;
            foreach (Expression child in inExpression.Children)
            {
                if (first)
                {
                    // 跳过第一个
                    first = false;
                    continue;
                }
                results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, child));
            }

            return results;
        }
    }
}
