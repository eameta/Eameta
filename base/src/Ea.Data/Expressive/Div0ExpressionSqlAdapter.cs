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
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof( Div0Expression ) )]
    sealed class Div0ExpressionSqlAdapter: AbstractExpressionSqlAdapter
    {
        Expression condition;

        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override DataType GetDataType(IDaoFactory factory, ICriteria criteria, Expression expression)
        {
            Div0Expression div0 = (Div0Expression)expression;
            DataType left = ExpressionSqlAdapterManager.GetDataType(factory, criteria, div0.Left);
            DataType right = ExpressionSqlAdapterManager.GetDataType(factory, criteria, div0.Right);
            if (left.PrecisionBased)
            {
                return left;
            }
            else if (right.PrecisionBased)
            {
                return right;
            }
            {
                return left;
            }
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
            Div0Expression div0 = (Div0Expression)expression;
            condition = new EqExpression(div0.Right, ValueExpression.Create(0));

            return new SqlStringBuilder(11)
                .Add(SqlString.OpenParen)
                .Add("case ")
                .Add("when ").Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, condition))
                    .Add(" then 0 ")
                .Add("else ")
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, div0.Left))
                .Add("/")
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, div0.Right))
                .Add(" end")
                .Add(SqlString.ClosedParen)
                .ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override ICollection<TypedValue> GetTypedValues(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            Div0Expression div0 = (Div0Expression)expression;
            List<TypedValue> results = new List<TypedValue>();
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, condition));
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, div0.Left));
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, div0.Right));
            return results;
        }
    }
}
