using System;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ParameterExpression : OperandExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PREFIX = "@";

        /// <summary>
        /// 
        /// </summary>
        public const char PREFIX_CHAR = '@';

        private readonly string name;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public ParameterExpression(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            this.name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(PREFIX).Append(Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new ParameterExpressionDisplayText(Name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new ParameterExpression(Name);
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
            if (expressionContext.Parameters.TryGet(runningContext, name, out object value))
            {
                return value;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public override bool IsEvaluable(ExpressionResource expressionResource)
        {
            return true;
        }

        /// <summary>
        /// 创建系统参数表达式
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static ParameterExpression CreateSystem<T>() where T : AbstractSystemParameter
        {
            return new ParameterExpression(AbstractSystemParameter.BuildName(typeof (T)));
        }
    }
}