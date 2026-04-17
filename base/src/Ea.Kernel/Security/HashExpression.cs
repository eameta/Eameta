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

namespace Ea.Security
{
    /// <summary>
    /// 计算Hash值
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 2)]
    public sealed class HashExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Hash";

        /// <summary>
        /// 
        /// </summary>
        public HashExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hashType"></param>
        /// <param name="data"></param>
        public HashExpression(Expression hashType, Expression data) : base(data, hashType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression HashType
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Data
        {
            get { return Children[1]; }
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
            return new HashExpression();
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
            string hashType = HashType.EvaluateInternal<string>(runningContext, expressionContext);
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return HashUtil.Compute(Plain.DeserializeEnum<HashType>(hashType), data);
        }
    }
}
