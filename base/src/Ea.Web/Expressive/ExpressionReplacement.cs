using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionReplacement
    {
        private readonly Expression current;
        private readonly Expression replacing;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="current"></param>
        /// <param name="replacing"></param>
        public ExpressionReplacement(Expression current, Expression replacing)
        {
            this.current = current;
            this.replacing = replacing;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Replacing
        {
            get { return replacing; }
        }
    }
}
