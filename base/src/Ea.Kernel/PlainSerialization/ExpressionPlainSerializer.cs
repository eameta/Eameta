using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressionPlainSerializer : AbstractPlainSerializer<Expression>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, Expression value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override Expression Deserialize(Kernel kernel, string text)
        {
            return ExpressionParser.Parse(kernel, text);
        }
    }
}
