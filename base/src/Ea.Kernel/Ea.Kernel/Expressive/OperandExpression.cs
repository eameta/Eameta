using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class OperandExpression: Expression
    {
        /// <summary>
        /// 
        /// </summary>
        protected OperandExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected OperandExpression( params Expression[] children )
            : base( children )
        {
        }
    }
}
