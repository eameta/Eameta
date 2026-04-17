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
    /// Java方式生成随机密钥
    /// </summary>
    /// <remarks>
    /// java代码如下：
    /// KeyGenerator kg = KeyGenerator.getInstance(KEY_ALGORITHM_AES);
    /// SecureRandom secureRandom = SecureRandom.getInstance("SHA1PRNG");
    /// secureRandom.setSeed(encryptPass.getBytes());
	/// kg.init(128, secureRandom);
	/// SecretKey secretKey = kg.generateKey();
    /// return new SecretKeySpec(secretKey.getEncoded(), KEY_ALGORITHM_AES);
    /// </remarks>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 1)]
    public sealed class AesJavaSecureRandomKeyExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "AesJavaSecureRandomKey";

        /// <summary>
        /// 
        /// </summary>
        public AesJavaSecureRandomKeyExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public AesJavaSecureRandomKeyExpression(Expression data)
            : base(data)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Data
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
            return new AesJavaSecureRandomKeyExpression();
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
            string data = Data.EvaluateInternal<string>(runningContext, expressionContext);
            // 使用SHA1哈希模拟SHA1PRNG的密钥生成逻辑
            using (var sha1 = SHA1.Create())
            {
                // 第一次SHA1哈希
                byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(data));
                // 第二次SHA1哈希（模拟PRNG的强化过程）
                byte[] strengthenedKey = sha1.ComputeHash(hash);
                // 取前16字节作为128位AES密钥
                byte[] keyBytes = new byte[16];
                Array.Copy(strengthenedKey, keyBytes, 16);
                return keyBytes;
            }
        }
    }
}
