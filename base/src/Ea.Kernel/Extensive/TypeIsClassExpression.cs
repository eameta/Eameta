using System;
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), ArgCount = 0)]
    public sealed class TypeIsClassExpression : ExtensionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "TypeIsClass";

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
        /// <param name="type"></param>
        /// <returns></returns>
        protected override bool Evaluate( Type type )
        {
            return type.IsClass;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new TypeIsClassExpression();
        }
    }
}