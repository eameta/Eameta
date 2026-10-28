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

using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 组装DataKey
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DataKey), Category = FunctionCategory.Data, ArgCount = 2)]
    public sealed class DataKeyBuildExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "DataKeyBuild";

        /// <summary>
        /// 
        /// </summary>
        public DataKeyBuildExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="id"></param>
        public DataKeyBuildExpression(Expression entity, Expression id) : base(entity, id)
        {
        }


        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new DataKeyBuildExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression EntityExpression
        {
            get => Children[0];
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression IdExpression
        {
            get => Children[1];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            Comb idValue = IdExpression.Evaluate<Comb>(runningContext, expressionContext);
            int entitySn = EntityExpression.Evaluate<int>(runningContext, expressionContext);
            return new DataKey(entitySn, idValue);
        }
    }
}
