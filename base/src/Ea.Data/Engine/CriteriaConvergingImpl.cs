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
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    internal sealed class CriteriaConvergingImpl : ICriteriaConverging
    {
        private CriteriaImpl criteria;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        internal CriteriaConvergingImpl( CriteriaImpl criteria )
        {
            this.criteria = criteria;
        }

        /// <summary>
        /// 合计
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public object Sum( string fieldName )
        {
            ArgumentValidation.CheckNull( "fieldName", fieldName );
            return Sum( new VariableExpression( fieldName ) );
        }

        /// <summary>
        /// 合计
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object Sum( Expression expression )
        {
            ArgumentValidation.CheckNull( "expression", expression );
            return criteria.ExecuteScalar( new SumExpression( expression ) );
        }

        /// <summary>
        /// 最小值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public object Min( string fieldName )
        {
            ArgumentValidation.CheckNull( "fieldName", fieldName );
            return Min( new VariableExpression( fieldName ) );
        }

        /// <summary>
        /// 最小值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object Min( Expression expression )
        {
            ArgumentValidation.CheckNull( "expression", expression );
            return criteria.ExecuteScalar( new MinExpression( expression ) );
        }

        /// <summary>
        /// 最大值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public object Max( string fieldName )
        {
            ArgumentValidation.CheckNull( "fieldName", fieldName );
            return Max(  new VariableExpression( fieldName ) );
        }

        /// <summary>
        /// 最大值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object Max( Expression expression )
        {
            ArgumentValidation.CheckNull( "expression", expression );
            return criteria.ExecuteScalar( new MaxExpression( expression ) );
        }

        /// <summary>
        /// 平均值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public object Average( string fieldName )
        {
            ArgumentValidation.CheckNull( nameof(fieldName), fieldName );
            return Average( new VariableExpression( fieldName ) );
        }

        /// <summary>
        /// 平均值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public object Average( Expression expression )
        {
            ArgumentValidation.CheckNull( nameof(expression), expression );
            return criteria.ExecuteScalar( new AvgExpression( expression ) );
        }
    }
}