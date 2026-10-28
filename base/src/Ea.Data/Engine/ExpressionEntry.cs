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
using Ea.Data.Primitive;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 在查询接口中使用的表达式项封装
    /// </summary>
    [Serializable]
    sealed class ExpressionEntry
    {
        private readonly ICriteria criteria;

        private readonly Expression expression;
        private readonly string alias;
        private readonly DataType dataType;

        private Expression reduceEvaluated;

        /// <summary>
        /// 在查询接口中使用的表达式项封装
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        public ExpressionEntry( ICriteria criteria, Expression expression )
        {
            Debug.Assert( criteria != null );
            Debug.Assert( expression != null );
            this.criteria = criteria;
            this.expression = expression;
            reduceEvaluated = expression;
        }

        /// <summary>
        /// 在查询接口中使用的表达式项封装
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        public ExpressionEntry( ICriteria criteria, Expression expression, string alias )
            : this( criteria, expression )
        {
            this.alias = alias;
        }

        /// <summary>
        /// 在查询接口中使用的表达式项封装
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        public ExpressionEntry( ICriteria criteria, Expression expression, string alias, DataType dataType )
            : this( criteria, expression, alias )
        {
            this.dataType = dataType;
        }

        /// <summary>
        /// 所属查询接口
        /// </summary>
        public ICriteria Criteria
        {
            get { return criteria; }
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get { return expression; }
        }

        /// <summary>
        /// 化简估值后的表达式
        /// </summary>
        public Expression ReduceEvaluated
        {
            get { return reduceEvaluated; }
        }

        /// <summary>
        /// 别名（在查询选择时使用）
        /// </summary>
        public string Alias
        {
            get { return alias; }
        }

        /// <summary>
        /// 数据类型（可能为空）
        /// </summary>
        public DataType DataType
        {
            get { return dataType; }
        }

        /// <summary>
        /// 执行化简估值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        internal void ReduceEvaluate( IRunningContext runningContext, ExpressionContext expressionContext )
        {
            reduceEvaluated = expression.Reduce( runningContext, expressionContext );
        }
    }
}
