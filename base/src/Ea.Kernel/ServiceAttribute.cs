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
