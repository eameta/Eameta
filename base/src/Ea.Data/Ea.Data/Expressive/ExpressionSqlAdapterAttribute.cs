using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class ExpressionSqlAdapterAttribute: Attribute
    {
        private readonly System.Type expressionType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionType"></param>
        public ExpressionSqlAdapterAttribute( System.Type expressionType )
        {
            this.expressionType = expressionType;
        }

        /// <summary>
        /// 
        /// </summary>
        public System.Type ExpressionType
        {
            get { return expressionType; }
        }
    }
}
