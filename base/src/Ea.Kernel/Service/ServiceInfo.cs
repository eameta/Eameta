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
    /// 服务信息
    /// </summary>
    public sealed class ServiceInfo
    {
        private readonly Type type;
        private readonly IService instance;
        private readonly ServiceStatus status;
        private readonly ICollection<Type> staticRequires;
        private readonly int invokeCount;
        private readonly string errMsg;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="instance"></param>
        /// <param name="status"></param>
        /// <param name="invokeCount"></param>
        /// <param name="errMsg"></param>
        internal ServiceInfo(Type type, IService instance, ServiceStatus status, HashSet<Type> staticRequires, int invokeCount, string errMsg)
        {
            this.type = type;
            this.instance = instance;
            this.status = status;
            this.staticRequires = staticRequires == null ? CUtil.EmptyTypes : (ICollection<Type>)new List<Type>(staticRequires);
            this.invokeCount = invokeCount;
            this.errMsg = errMsg;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            return kernel.Resource.GetString(Type) ?? Type.Name;
        }

        /// <summary>
        /// 服务类型
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IService Instance
        {
            get { return instance; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ServiceStatus Status
        {
            get { return status; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Type> StaticRequires
        {
            get { return staticRequires; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int InvokeCount
        {
            get { return invokeCount; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ErrMsg
        {
            get { return errMsg; }
        }

        /// <summary>
        /// 优先级（小的排在前面）
        /// </summary>
        public int Priority
        {
            get;
            internal set;
        }
    }
}
