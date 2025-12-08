using System.Collections.Generic;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExpressionResourceProvider : IExpressionResourceProvider
    {
        private bool initialized;

        /// <summary>
        /// 变量来源资源提供器
        /// </summary>
        public virtual IVariableSourceResourceProvider VariableSources
        {
            get { return null; }
        }

        /// <summary>
        /// 参数资源提供器
        /// </summary>
        public virtual IParameterResourceProvider Parameters
        {
            get { return null; }
        }

        #region 序列化和反序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        internal void InternalPostDeserialize(Kernel kernel, string[] arguments)
        {
            PostDeserialize(kernel, arguments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected virtual void PostDeserialize(Kernel kernel, string[] arguments)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        internal void InternalAppendArguments(Kernel kernel, List<string> arguments)
        {
            arguments.Add(Plain.Serialize(GetType()));
            AppendArguments(kernel, arguments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected virtual void AppendArguments(Kernel kernel, List<string> arguments)
        {
        }

        #endregion

        /// <summary>
        /// 是否已初始化
        /// </summary>
        public bool Initialized
        {
            get { return initialized; }
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public IExpressionResourceProvider Initialize(IRunningContext runningContext)
        {
            InnerInitialize(runningContext);
            SetInitialized();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InnerInitialize(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected void SetInitialized()
        {
            initialized = true;
        }

        #endregion
    }
}
