using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Ea.Properties;

namespace Ea.Service
{
    /// <summary>
    /// 服务循环引用异常
    /// </summary>
    [Serializable]
    public class ServiceCycleException: EaException
    {
        private readonly Type serviceType;

        /// <summary>
        /// 服务循环引用异常
        /// </summary>
        /// <param name="serviceType"></param>
        public ServiceCycleException(Type serviceType)
            : base(Formatter.String(Resources.Ex_Ea_Service_ServiceCycleException_Message, serviceType))
        {
            this.serviceType = serviceType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ServiceCycleException(SerializationInfo info, StreamingContext context)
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
