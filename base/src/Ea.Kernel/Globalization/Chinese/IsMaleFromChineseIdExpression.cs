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
    /// 从中国身份证号获取是否是男性
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Text, ArgCount = 1)]
    public sealed class IsMaleFromChineseIdExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "IsMaleFromChineseId";

        /// <summary>
        /// 
        /// </summary>
        public IsMaleFromChineseIdExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idNo"></param>
        public IsMaleFromChineseIdExpression(Expression idNo) : base(idNo)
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
            return new IsMaleFromChineseIdExpression();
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
            if (idNo == null || !IdCardUtil.CheckIdCard(idNo))
            {
                return false;
            }

            string sexCode;
            if (idNo.Length == 18)
            {
                sexCode = idNo.Substring(14, 3);
            }
            else if (idNo.Length == 15)
            {
                sexCode = idNo.Substring(12, 3);
            }
            else
            {
                return false;
            }

            // 性别代码为偶数是女性奇数为男性
            try
            {
                return int.Parse(sexCode) % 2 != 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
