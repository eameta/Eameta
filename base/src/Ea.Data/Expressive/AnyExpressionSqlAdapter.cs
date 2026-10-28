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
    [ExpressionSqlAdapter( typeof(AnyExpression) )]
    sealed class AnyExpressionSqlAdapter: AbstractExpressionSqlAdapter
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
            foreach (Expression child in expression.Children)
            {
                if (child is CaseExpression _case)
                {
                    if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
                    {
                        return ExpressionSqlAdapterManager.GetDataType(factory, criteria, _case.Expression);
                    }
                }
                else
                {
                    return ExpressionSqlAdapterManager.GetDataType(factory, criteria, child);
                }
            }
            return ObjectType.Default;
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
            foreach (Expression child in expression.Children)
            {
                if (child is CaseExpression _case)
                {
                    if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
                    {
                        return ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, _case.Expression);
                    }
                }
                else
                {
                    return ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, child);
                }
            }
            return SqlString.Empty;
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
            foreach (Expression child in expression.Children)
            {
                if (child is CaseExpression _case)
                {
                    if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
                    {
                        return ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, _case.Expression);
                    }
                }
                else
                {
                    return ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, child);
                }
            }
            return new List<TypedValue>();
        }
    }
}
