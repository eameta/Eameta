using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 压缩表达式，用于不方便明文传输表达式<see cref="Expression"/>的地方，比如用querystring传递，明文会被安全攻防检测为风险
    /// </summary>
    public sealed class ExpressionCompressed
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        public ExpressionCompressed(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            Value = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Value
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Util.ZipBase64Url(Value.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<ExpressionCompressed>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, ExpressionCompressed value)
            {
                return Util.ZipBase64Url(kernel.Plain.Serialize(value.Value));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override ExpressionCompressed Deserialize(Kernel kernel, string text)
            {
                return new ExpressionCompressed(kernel.Plain.Deserialize<Expression>(Util.UnzipBase64Url(text)));
            }
        }
    }
}
