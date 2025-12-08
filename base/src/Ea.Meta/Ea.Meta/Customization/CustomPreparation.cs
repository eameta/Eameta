using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CustomPreparation : ICustomPreparation
    {
        /// <summary>
        /// 执行本步骤的启动动作
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            DataConfigurationSection configurationSection = DataConfigurationSection.GetCurrent();
            CustomAccessObject.SynchronizeSchema(runningContext, configurationSection);

            if (runningContext.Kernel.Configuration.Compare(runningContext))
            {
                throw new KernelPrepareException(false);
            }
        }
    }
}
