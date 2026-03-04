using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FunctionExpressionDisplayText: ExpressionDisplayText
    {
        private readonly Type type;
        readonly string functionName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="functionName"></param>
        internal FunctionExpressionDisplayText(Type type, string functionName)
        {
            this.type = type;
            this.functionName = functionName;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string FunctionName
        {
            get => functionName;
        }
    }
}
