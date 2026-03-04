using Ea.Workflowing.Web.Properties;
using System;
using System.Collections.Generic;
using System.Resources;
using System.Text;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ResourceManagerProvider : IResourceManagerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ResourceManager Get()
        {
            return Resources.ResourceManager;
        }
    }
}
