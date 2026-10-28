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
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 5)]
    public sealed class AesEncryptExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "AesEncrypt";

        /// <summary>
        /// 
        /// </summary>
        public AesEncryptExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="padding"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <param name="data"></param>
        public AesEncryptExpression(Expression mode, Expression padding, Expression key, Expression iv, Expression data)
            : base(data, key, iv, mode, padding)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Mode
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Padding
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Key
        {
            get { return Children[2]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Iv
        {
            get { return Children[3]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Data
        {
            get { return Children[4]; }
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
            return new AesEncryptExpression();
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
            CipherMode mode = CipherMode.ECB;
            string modeString = Mode.EvaluateInternal<string>(runningContext, expressionContext);
            if (!string.IsNullOrEmpty(modeString))
            {
                mode = Enum.Parse<CipherMode>(modeString, true);
            }

            PaddingMode padding = PaddingMode.PKCS7;
            string paddingString = Padding.EvaluateInternal<string>(runningContext, expressionContext);
            if (!string.IsNullOrEmpty(paddingString))
            {
                padding = Enum.Parse<PaddingMode>(paddingString, true);
            }

            byte[] key = Key.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] iv = Iv.EvaluateInternal<byte[]>(runningContext, expressionContext);
            if (iv == null)
            {
                iv = key;
            }

            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);

            return AesCrypt.Encrypt(mode, padding, key, iv, data);
        }
    }
}
