using Ea.Aliyun.Oss.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Aliyun.Oss
{
    /// <summary>
    /// 
    /// </summary>
    public class ResourceManagerProvider : IResourceManagerProvider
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