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
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 3)]
    public sealed class Sm4EncryptExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm4Encrypt";

        /// <summary>
        /// 
        /// </summary>
        public Sm4EncryptExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="algorithm">算法</param>
        /// <param name="key">密钥</param>
        /// <param name="data">数据</param>
        public Sm4EncryptExpression(Expression algorithm, Expression key, Expression data) : base(data, key, algorithm)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Algorithm
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Key
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Data
        {
            get { return Children[2]; }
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
            return new Sm4EncryptExpression();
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
            string algorithm = Algorithm.EvaluateInternal<string>(runningContext, expressionContext);
            byte[] key = Key.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return Sm4Crypt.Encrypt(key, data, algorithm);
        }
    }
}
