using System;
using System.Collections.Generic;
using System.Resources;
using System.Text;
using Ea.Properties;

namespace Ea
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
