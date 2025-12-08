using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 客制化基类
    /// </summary>
    public abstract class Custom
    {
        private readonly string relativePath;

        /// <summary>
        /// 
        /// </summary>
        protected Custom()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="relativePath"></param>
        protected Custom(string relativePath)
        {
            this.relativePath = relativePath;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string RelativePath
        {
            get { return relativePath; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            InitializeImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
        }
    }
}
