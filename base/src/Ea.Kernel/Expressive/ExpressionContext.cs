using System;
using Ea.Data;
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式上下文
    /// </summary>
    /// <remarks>
    /// 
    /// </remarks>
    public sealed class ExpressionContext
    {
        private ExpressionContextProviderCollection providers;
        private VariableSourceAccessObject variableSources;
        private ParameterAccessObject parameters;

        /// <summary>
        /// 表达式上下文
        /// </summary>
        /// <param name="resource"></param>
        internal ExpressionContext(ExpressionResource resource)
        {
            ArgumentValidation.CheckNull(nameof(resource), resource);
            Resource = resource;
        }

        /// <summary>
        /// 表达式上下文
        /// </summary>
        /// <param name="parent">上级表达式上下文（如为空则建议改用<see cref="ExpressionContext.Create(IRunningContext, ExpressionResource)"/>）</param>
        /// <param name="resource"></param>
        public ExpressionContext(ExpressionContext parent, ExpressionResource resource)
        {
            ArgumentValidation.CheckNull(nameof(resource), resource);
            Resource = resource;
            Parent = parent;
        }

        /// <summary>
        /// 数据资源映射后的表达式上下文
        /// </summary>
        /// <param name="original"></param>
        /// <param name="mapping"></param>
        public ExpressionContext(ExpressionContext original, DataResourceMapping mapping)
        {
            ArgumentValidation.CheckNull(nameof(original), original);
            ArgumentValidation.CheckNull(nameof(mapping), mapping);
            Original = original;
            Resource = new ExpressionResource(original.Resource, mapping);
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource Resource
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionContext Parent
        {
            get;
        }

        /// <summary>
        /// 映射前的表达式上下文
        /// </summary>
        public ExpressionContext Original
        {
            get;
        }

        /// <summary>
        /// 表达式上下文提供器
        /// </summary>
        public ExpressionContextProviderCollection Providers
        {
            get { return providers ??= new ExpressionContextProviderCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public VariableSourceAccessObject VariableSources
        {
            get { return variableSources ??= new VariableSourceAccessObject(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public ParameterAccessObject Parameters
        {
            get { return parameters ??= new ParameterAccessObject(this); }
        }

        /// <summary>
        /// 创建根表达式上下文（已加入基本提供器）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <returns></returns>
        public static ExpressionContext Create(IRunningContext runningContext, ExpressionResource resource)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(resource), resource);

            ExpressionContext expressionContext = new ExpressionContext(resource);
            foreach (IExpressionContextProvider provider in ExpressionResourceAndContextProviderFactory.GetInstance(runningContext.Kernel).CreateContexts(runningContext))
            {
                expressionContext.Providers.Add(provider);
            }
            return expressionContext;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="original"></param>
        /// <param name="mapping"></param>
        /// <returns></returns>
        public static ExpressionContext Create(ExpressionContext original, DataResourceMapping mapping)
        {
            ArgumentValidation.CheckNull(nameof(original), original);
            ArgumentValidation.CheckNull(nameof(mapping), mapping);
            return new ExpressionContext(original, mapping);
        }
    }
}