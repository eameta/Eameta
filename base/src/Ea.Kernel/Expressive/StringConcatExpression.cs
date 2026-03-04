using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = -1)]
    public sealed class StringConcatExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "StringConcat";

        /// <summary>
        /// 
        /// </summary>
        public StringConcatExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public StringConcatExpression(params Expression[] args) : base(args)
        {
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
            return new StringConcatExpression();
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
            StringBuilder builder = new StringBuilder();
            Plain plain = runningContext.Kernel.Plain;
            foreach(Expression child in Children)
            {
                object value = child.EvaluateInternal(runningContext, expressionContext, BaseTypeUtil.TypeObject);
                if (value != null)
                {
                    if (plain.IsSerializable(value.GetType()))
                    {
                        builder.Append(plain.Serialize(value));
                    }
                    else
                    {
                        builder.Append(value);
                    }
                }
            }
            return builder.ToString();
        }
    }
}
