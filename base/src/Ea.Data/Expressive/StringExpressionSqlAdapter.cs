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
    [ExpressionSqlAdapter( typeof( StringExpression ) )]
    sealed class StringExpressionSqlAdapter: AbstractExpressionSqlAdapter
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
            return new StringType( ((StringExpression) expression).Value.Length );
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
            StringExpression stringExpression = (StringExpression)expression;

            // 这里是否可以考虑按名字加入参数
            SqlParameter sqlParameter = SqlParameter.GenerateParameter( null, new StringType( stringExpression.Value.Length ) );
            SqlStringBuilder builder = new SqlStringBuilder();
            builder.Add( sqlParameter );

            if (options.IsLikePattern)
            {
                // 要求处理转义
                criteria.Items[expression] = true;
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
            StringExpression stringExpression = (StringExpression)expression;
            string value = stringExpression.Value;
            if (criteria.Items.Contains(expression) && (bool)criteria.Items[expression])
            {
                value = factory.Driver.ProcessLikePattern(value);
            }
            return new TypedValue[]
                         {
                             // Sql不允许字符串长度为0，这里特殊处理判断
                             new TypedValue(new StringType(value.Length == 0 ? 1 : value.Length), value)
                         };
        }
    }
}
