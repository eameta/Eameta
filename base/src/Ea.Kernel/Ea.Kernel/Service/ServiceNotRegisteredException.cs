using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Ea.Properties;
using Microsoft.SqlServer.Server;

namespace Ea.Service
{
    /// <summary>
    /// 服务未注册异常
    /// </summary>
    [Serializable]
    public class ServiceNotRegisteredException: EaException
    {
        private readonly Type serviceType;

        /// <summary>
        /// 服务未注册异常
        /// </summary>
        /// <param name="serviceType"></param>
        public ServiceNotRegisteredException(Type serviceType)
            : base(Formatter.String(Resources.Ex_Ea_Service_ServiceContainer_ServiceNotRegistered, serviceType))
        {
            this.serviceType = serviceType;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ServiceNotRegisteredException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ServiceType
        {
            get { return serviceType; }
        }
    }
}
