using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据存储器准备步骤
    /// </summary>
    sealed class MetaStoragePreparation : IMetaStoragePreparation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            try
            {
                DataConfigurationSection configurationSection = DataConfigurationSection.GetCurrent();
                BasicMetaAccessObject.SynchronizeSchema(runningContext, configurationSection);
                SpecialMetaAccessObject.SynchronizeSchema(runningContext, configurationSection);
                ImplementMetaAccessObject.SynchronizeSchema(runningContext, configurationSection);
            }
            catch(Exception ex)
            {
                if (ex is KernelErrorException)
                {
                    throw;
                }
                else
                {
                    throw new KernelErrorException($"准备元数据存储器时发生异常：{ex.Message}。", KernelErrorType.DbConnFail, ex);
                }
            }
        }
    }
}
