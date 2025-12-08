using System;
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), ArgCount = 1)]
    public sealed class TypeAssignableFromExpression : ExtensionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "TypeAssignableFrom";

        private Type baseType;

        /// <summary>
        /// 
        /// </summary>
        internal TypeAssignableFromExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseType"></param>
        public TypeAssignableFromExpression(Type baseType) : base(new StringExpression(Plain.Serialize(baseType)))
        {
            ArgumentValidation.CheckNull(nameof(baseType), baseType);
            this.baseType = baseType;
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
        /// <param name="type"></param>
        /// <returns></returns>
        protected override bool Evaluate( Type type )
        {
            return baseType.IsAssignableFrom( type );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            TypeAssignableFromExpression expression = new TypeAssignableFromExpression();
            expression.baseType = baseType;
            return expression;
        }
    }
}