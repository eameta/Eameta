// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
