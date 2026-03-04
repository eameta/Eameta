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
    public sealed class AesDecryptExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "AesDecrypt";

        /// <summary>
        /// 
        /// </summary>
        public AesDecryptExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <param name="mode"></param>
        /// <param name="padding"></param>
        public AesDecryptExpression(Expression data, Expression key, Expression iv, Expression mode, Expression padding)
            : base(data, key, iv, mode, padding)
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
        public Expression Key
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Iv
        {
            get { return Children[2]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Mode
        {
            get { return Children[3]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Padding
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
            return new AesDecryptExpression();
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
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] key = Key.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] iv = Iv.EvaluateInternal<byte[]>(runningContext, expressionContext);
            if (iv == null)
            {
                iv = key;
            }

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

            return AesCrypt.Decrypt(data, key, iv, mode, padding);
        }
    }
}
