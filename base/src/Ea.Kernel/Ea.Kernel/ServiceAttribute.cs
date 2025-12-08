using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 服务实现描述特征
    /// </summary>
    public sealed class ServiceAttribute: Attribute
    {
        private readonly Type serviceType;
        private readonly Type[] requires;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="requires"></param>
        public ServiceAttribute( Type serviceType, params Type[] requires )
        {
            this.serviceType = serviceType;
            this.requires = requires;
        }

        /// <summary>
        /// 服务类型
        /// </summary>
        public Type ServiceType
        {
            get { return serviceType; }
        }

        /// <summary>
        /// 依赖的服务类型
        /// </summary>
        public Type[] Requires
        {
            get { return requires; }
        }
    }
}
