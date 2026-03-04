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
        /// <param name="data">数据</param>
        /// <param name="key">密钥</param>
        /// <param name="algorithm">算法</param>
        public Sm4EncryptExpression(Expression data, Expression key, Expression algorithm) : base(data, key, algorithm)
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
        public Expression Algorithm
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
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] key = Key.EvaluateInternal<byte[]>(runningContext, expressionContext);
            string algorithm = Algorithm.EvaluateInternal<string>(runningContext, expressionContext);
            return Sm4Crypt.Encrypt(data, key, algorithm);
        }
    }
}
