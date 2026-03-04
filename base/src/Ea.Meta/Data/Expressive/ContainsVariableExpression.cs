using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Data, ArgCount = 1)]
    public class ContainsVariableExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "ContainsVariable";

        /// <summary>
        /// 
        /// </summary>
        public ContainsVariableExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        public ContainsVariableExpression(string variableName) : base(new StringExpression(variableName))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression VariableName
        {
            get { return Children[0]; }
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
            return new ContainsVariableExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(TokenDisplayText).Append(ExpressionBracketDisplayText.Left);
            VariableName.WriteDisplayText(builder, options);
            builder.Append(ExpressionBracketDisplayText.Right);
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
            string variableName = VariableName.Evaluate<string>(runningContext, expressionContext);
            return expressionContext.VariableSources.TryGet(runningContext, variableName, out _);
        }
    }
}
