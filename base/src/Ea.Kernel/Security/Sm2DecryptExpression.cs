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
    public sealed class Sm2DecryptExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm2Decrypt";

        /// <summary>
        /// 
        /// </summary>
        public Sm2DecryptExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="privateKey">私钥</param>
        /// <param name="mode">模式</param>
        public Sm2DecryptExpression(Expression data, Expression privateKey, Expression mode) : base(data, privateKey, mode)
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
        public Expression PrivateKey
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Mode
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
            return new Sm2DecryptExpression();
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
            string privateKey = PrivateKey.EvaluateInternal<string>(runningContext, expressionContext);
            string mode = Mode.EvaluateInternal<string>(runningContext, expressionContext);
            return Sm2Crypt.Decrypt(data, privateKey, mode);
        }
    }
}
