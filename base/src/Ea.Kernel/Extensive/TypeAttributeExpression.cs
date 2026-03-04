using System;
using Ea.Expressive;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), ArgCount = 2)]
    public sealed class TypeAttributeExpression : ExtensionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "TypeAttribute";

        private Type attributeType;
        private bool inherit;

        /// <summary>
        /// 
        /// </summary>
        internal TypeAttributeExpression()
        {
        }

        /// <summary>
        /// 以特征方式声明扩展点的表达式
        /// </summary>
        /// <param name="attributeType"></param>
        /// <param name="inherit"></param>
        public TypeAttributeExpression(Type attributeType, bool inherit)
            : base(new StringExpression(Plain.Serialize(attributeType)), inherit ? (Expression)TrueExpression.Instance : FalseExpression.Instance)
        {
            ArgumentValidation.CheckNull(nameof(attributeType), attributeType);

            this.attributeType = attributeType;
            this.inherit = inherit;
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
            return type.IsDefined( attributeType, inherit );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            TypeAttributeExpression expression = new TypeAttributeExpression();
            expression.attributeType = attributeType;
            expression.inherit = inherit;
            return expression;
        }
    }
}