using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SpecialMetaAccessObject: AbstractMetaAccessObject
    {
        private const string ENTITY_NAME = "___meta_special";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        public SpecialMetaAccessObject(IRunningContext runningContext, DataConfigurationSection configurationSection)
            : base(runningContext, configurationSection, MetaStoreType.Special, ENTITY_NAME)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        internal static void SynchronizeSchema(IRunningContext runningContext, DataConfigurationSection configurationSection)
        {
            SynchronizeSchema(runningContext, configurationSection, ENTITY_NAME);
        }
    }
}
