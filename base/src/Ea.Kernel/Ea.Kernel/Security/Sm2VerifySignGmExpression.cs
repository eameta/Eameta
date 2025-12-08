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
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Security, ArgCount = 3)]
    public sealed class Sm2VerifySignGmExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm2VerifySignGm";

        /// <summary>
        /// 
        /// </summary>
        public Sm2VerifySignGmExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="signature">签名</param>
        /// <param name="publicKey">公钥</param>
        public Sm2VerifySignGmExpression(Expression data, Expression signature, Expression publicKey) : base(data, signature, publicKey)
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
        public Expression Signature
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression PublicKey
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
            return new Sm2VerifySignGmExpression();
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
            byte[] signature = Signature.EvaluateInternal<byte[]>(runningContext, expressionContext);
            string publicKey = PublicKey.EvaluateInternal<string>(runningContext, expressionContext);
            return Sm2Crypt.VerifySignGm(data, signature, publicKey);
        }
    }
}
