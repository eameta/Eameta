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

namespace Ea.Service
{
    /// <summary>
    /// 
    /// </summary>
    public interface IServiceContainer : IDisposable
    {
        /// <summary>
        /// 已注册服务数量
        /// </summary>
        int Count { get; }

        /// <summary>
        /// 已注册服务类型
        /// </summary>
        ICollection<Type> ServiceTypes { get; }

        /// <summary>
        /// 注册服务类型
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="implementType"></param>
        /// <param name="requires"></param>
        void Register(Type serviceType, Type implementType, Type[] requires);

        /// <summary>
        /// 指定类型是否已注册
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        bool IsRegistered( Type serviceType );

        /// <summary>
        /// 尝试取得指定服务，没有时返回空
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        IService Peep( Type serviceType );

        /// <summary>
        /// 确保获取指定类型的服务，没有时自动创建
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        IService EnsureGet( IRunningContext runningContext, Type serviceType );

        /// <summary>
        /// 释放指定类型的服务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        void Release( IRunningContext runningContext, Type serviceType );

        /// <summary>
        /// 获取静态依赖关系
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        ICollection<Type> GetStaticRequires(Type serviceType);

        /// <summary>
        /// 根据依赖关系排序
        /// </summary>
        /// <returns></returns>
        IList<ServiceInfo> SortByRequires();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        ServiceInfo GetInfo(Type serviceType);

        /// <summary>
        /// 获取全部服务的状态（以最差的状态为准）
        /// </summary>
        /// <returns></returns>
        ServiceStatus GetAllStatus();
    }
}
