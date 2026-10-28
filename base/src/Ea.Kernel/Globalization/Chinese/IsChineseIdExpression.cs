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

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 是否为有效的中国身份证号
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Text, ArgCount = 1)]
    public class IsChineseIdExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "IsChineseId";

        /// <summary>
        /// 
        /// </summary>
        public IsChineseIdExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idNo"></param>
        public IsChineseIdExpression(Expression idNo) : base(idNo)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression IdNo
        {
            get { return Children[0]; }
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
            return new IsChineseIdExpression();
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
            string idNo = IdNo.EvaluateInternal<string>(runningContext, expressionContext);
            return idNo != null && IdCardUtil.CheckIdCard(idNo);
        }
    }
}
