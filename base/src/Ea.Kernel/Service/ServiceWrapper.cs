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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Service
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ServiceWrapper: IDisposable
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

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            IDisposable disposable = service as IDisposable;
            disposable?.Dispose();
        }
    }
}
