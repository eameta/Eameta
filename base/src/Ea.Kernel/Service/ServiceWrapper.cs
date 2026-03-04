using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Service
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ServiceWrapper
    {
        private readonly IService service;
        private readonly string errMsg;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        /// <param name="errMsg"></param>
        public ServiceWrapper(IService service, string errMsg)
        {
            this.service = service;
            this.errMsg = errMsg;
        }

        /// <summary>
        /// 
        /// </summary>
        public IService Service
        {
            get { return service; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ErrMsg
        {
            get { return errMsg; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="staticRequires"></param>
        /// <param name="invokeCount"></param>
        /// <returns></returns>
        internal ServiceInfo CreteServiceInfo(Type serviceType, HashSet<Type> staticRequires, int invokeCount)
        {
            return new ServiceInfo(serviceType,
                                    service,
                                    String.IsNullOrEmpty(ErrMsg) ? ServiceStatus.Run : ServiceStatus.Warn,
                                    staticRequires,
                                    invokeCount,
                                    ErrMsg);
        }
    }
}
