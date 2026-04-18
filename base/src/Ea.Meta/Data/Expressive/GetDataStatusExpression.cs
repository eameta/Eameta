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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Data, ArgCount = 2)]
    public sealed class GetDataStatusExpression: FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetDataStatus";

        /// <summary>
        /// 
        /// </summary>
        public GetDataStatusExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        public GetDataStatusExpression(Expression sourcePrefix, Expression joinPrefix)
            : base(sourcePrefix, joinPrefix)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression SourcePrefix
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression JoinPrefix
        {
            get => Children[1];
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
            return new GetDataStatusExpression();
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
            string sourcePrefix = SourcePrefix.Evaluate<string>(runningContext, expressionContext);
            Edata source = expressionContext.VariableSources.Get<Edata>(runningContext, sourcePrefix);

            string joinPrefix = JoinPrefix.Evaluate<string>(runningContext, expressionContext);
            if (string.IsNullOrEmpty(joinPrefix))
            {
                return source.Status.ToString();
            }

            Edata first = JoinSequence.Parse(runningContext, source.EntityName, joinPrefix).InquiryFirst(runningContext, source, null);
            return first != null ? first.Status.ToString() : null;
        }
    }
}
