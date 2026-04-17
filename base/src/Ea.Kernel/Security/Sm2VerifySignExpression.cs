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
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Security, ArgCount = 4)]
    public sealed class Sm2VerifySignExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm2VerifySign";

        /// <summary>
        /// 
        /// </summary>
        public Sm2VerifySignExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="publicKey">公钥</param>
        /// <param name="id">ID</param>
        /// <param name="data">数据</param>
        /// <param name="signature">签名</param>
        public Sm2VerifySignExpression(Expression publicKey, Expression id, Expression data, Expression signature) : base(data, signature, publicKey, id)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression PublicKey
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Id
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
        public Expression Signature
        {
            get { return Children[3]; }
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
            return new Sm2VerifySignExpression();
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
            string publicKey = PublicKey.EvaluateInternal<string>(runningContext, expressionContext);
            byte[] id = Id.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] signature = Signature.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return Sm2Crypt.VerifySign(publicKey, id, data, signature);
        }
    }
}
