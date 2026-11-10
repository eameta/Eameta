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
using System.Reflection;
using Ea.Data;
using Ea.Data.Graphic;
using Ea.Properties;

namespace Ea.Service
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ServiceContainer : IServiceContainer
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Dictionary<Type, LifeSpanController> controllers = new Dictionary<Type, LifeSpanController>();
        private Dictionary<Type, HashSet<Type>> staticRequires = new Dictionary<Type, HashSet<Type>>();
        private Dictionary<Type, HashSet<Type>> staticInfections = new Dictionary<Type, HashSet<Type>>();

        private Duality<IList<ServiceInfo>, Dictionary<Type, ServiceInfo>> serviceInfoCache;

        private bool disposed;

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return controllers.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Type> ServiceTypes
        {
            get { return controllers.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="implementType"></param>
        /// <param name="requires"></param>
        void IServiceContainer.Register(Type serviceType, Type implementType, Type[] requires)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            ArgumentValidation.CheckNull(nameof(implementType), implementType);

            LifeSpanController controller = new LifeSpanController(serviceType, implementType);
            try
            {
                controllers.Add(serviceType, controller);
            }
            catch(ArgumentException ex)
            {
                throw new ServiceException(Formatter.String(Resources.Ex_Ea_Service_ServiceContainer_ServiceHasRegistered, serviceType, controllers[serviceType].ImplementType), ex);
            }

            // 根据依赖关系计算影响关系（互为反向）
            if (requires == null || requires.Length <= 0)
            {
                return;
            }

            CUtil.EnsureGet<Type, HashSet<Type>>(staticRequires, serviceType).UnionWith(requires);
            foreach (Type require in requires)
            {
                CUtil.EnsureGet<Type, HashSet<Type>>(staticInfections, require).Add(serviceType);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public bool IsRegistered(Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            return controllers.ContainsKey(serviceType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public IService Peep(Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            ServiceWrapper wrapper = PeepImpl(serviceType);
            return wrapper == null ? null : wrapper.Service;
        }

        /// <summary>
        /// 尝试取得指定类型的服务，没有时不自动创建（服务不存在或正在重启时返回空）
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        IService IServiceContainer.TryGet(Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            ServiceWrapper wrapper = PeepImpl(serviceType);
            return wrapper == null ? null : wrapper.Service;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        private ServiceWrapper PeepImpl(Type serviceType)
        {
            LifeSpanController controller;
            if (controllers.TryGetValue(serviceType, out controller))
            {
                return controller.Peep();
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        IService IServiceContainer.EnsureGet(IRunningContext runningContext, Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);

            // 获取正在启动中的服务
            IService service = runningContext.GetObject(serviceType.FullName) as IService;
            if (service != null)
            {
                return service;
            }

            LifeSpanController controller;
            if (controllers.TryGetValue(serviceType, out controller))
            {
                return controller.EnsureGet(runningContext).Service;
            }
            throw new ServiceNotRegisteredException(serviceType);
        }

        #region 依赖关系

        /// <summary>
        /// 获取静态依赖关系
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public ICollection<Type> GetStaticRequires(Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);

            HashSet<Type> requires;
            if (staticRequires.TryGetValue(serviceType, out requires))
            {
                return new List<Type>(requires).AsReadOnly();
            }

            return CUtil.EmptyTypes;
        }

        #endregion

        #region 根据依赖关系排序

        /// <summary>
        /// 根据依赖关系排序
        /// </summary>
        /// <returns></returns>
        public IList<ServiceInfo> SortByRequires()
        {
            return EnsureGetServiceInfoCache().One;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        public ServiceInfo GetInfo(Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            return EnsureGetServiceInfoCache().Two[serviceType];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ServiceStatus GetAllStatus()
        {
            foreach (ServiceInfo serviceInfo in SortByRequires())
            {
                if (serviceInfo.Status == ServiceStatus.Error)
                {
                    return ServiceStatus.Error;
                }
                else if (serviceInfo.Status == ServiceStatus.Warn)
                {
                    return ServiceStatus.Warn;
                }
            }
            return ServiceStatus.Run;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Duality<IList<ServiceInfo>, Dictionary<Type, ServiceInfo>> EnsureGetServiceInfoCache()
        {
            var cache = serviceInfoCache;
            if (cache == null)
            {
                cache = CreateServiceInfoCache();
            }
            return cache;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Duality<IList<ServiceInfo>, Dictionary<Type, ServiceInfo>> CreateServiceInfoCache()
        {
            Graph<Type> graph = new Graph<Type>();
            foreach (Type type in ServiceTypes)
            {
                graph.Nodes.Add(new Node<Type>(type, CreateServiceInfo(type)));
            }

            foreach (Type type in ServiceTypes)
            {
                foreach (Type require in GetStaticRequires(type))
                {
                    graph.Arcs.Add(new Arc<Type>(type, require));
                }
            }

            List<ServiceInfo> results = new List<ServiceInfo>();
            foreach (Node<Type> node in graph.PopNonefferentsUntilNotFound())
            {
                results.Add((ServiceInfo)node.Data);
            }
            foreach (Node<Type> node in graph.Nodes)
            {
                results.Add((ServiceInfo)node.Data);
            }

            Dictionary<Type, ServiceInfo> map = new();
            int priority = 1;
            foreach(ServiceInfo info in results)
            {
                info.Priority = priority++;
                map.Add(info.Type, info);
            }
            return new(results.AsReadOnly(), map);
        }

        /// <summary>
        /// 创建服务信息
        /// </summary>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        private ServiceInfo CreateServiceInfo(Type serviceType)
        {
            LifeSpanController controller = controllers[serviceType];
            HashSet<Type> requires;
            staticRequires.TryGetValue(serviceType, out requires);
            return controller.CreateInfo(requires);
        }

        #endregion

        #region 释放

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        void IServiceContainer.Release(IRunningContext runningContext, Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            ReleaseImpl(runningContext, serviceType, new HashSet<Type>());
        }

        /// <summary>
        /// 重启指定类型的服务（释放后重新启动）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        void IServiceContainer.Restart(IRunningContext runningContext, Type serviceType)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(serviceType), serviceType);
            RestartImpl(runningContext, new Type[] { serviceType });
        }

        /// <summary>
        /// 批量重启指定类型的服务（先整轮释放，再整轮启动）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceTypes"></param>
        void IServiceContainer.Restart(IRunningContext runningContext, IEnumerable<Type> serviceTypes)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(serviceTypes), serviceTypes);
            RestartImpl(runningContext, serviceTypes);
        }

        /// <summary>
        /// 重启实现：先对目标及静态感染闭包打标记，再整轮释放、整轮启动，最后清除标记。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceTypes"></param>
        private void RestartImpl(IRunningContext runningContext, IEnumerable<Type> serviceTypes)
        {
            List<Type> list = new List<Type>(serviceTypes);
            HashSet<Type> collected = new HashSet<Type>();
            foreach (Type serviceType in list)
            {
                CollectInfections(serviceType, collected);
            }

            List<Type> targets = new List<Type>(collected);
            // 固定顺序，避免多线程以不同顺序打标记造成死锁
            targets.Sort(delegate (Type type1, Type type2) { return String.CompareOrdinal(type1.FullName, type2.FullName); });

            List<LifeSpanController> entered = new List<LifeSpanController>(targets.Count);
            try
            {
                foreach (Type type in targets)
                {
                    LifeSpanController controller;
                    if (controllers.TryGetValue(type, out controller))
                    {
                        controller.EnterRestart();
                        entered.Add(controller);
                    }
                }

                // 整轮释放
                foreach (Type type in list)
                {
                    ReleaseImpl(runningContext, type, new HashSet<Type>());
                }

                // 整轮启动
                foreach (Type type in list)
                {
                    ((IServiceContainer)this).EnsureGet(runningContext, type);
                }
            }
            finally
            {
                for (int i = entered.Count - 1; i >= 0; i--)
                {
                    entered[i].ExitRestart();
                }
            }
        }

        /// <summary>
        /// 收集指定服务及其静态感染闭包
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="results"></param>
        private void CollectInfections(Type serviceType, HashSet<Type> results)
        {
            if (!results.Add(serviceType))
            {
                return;
            }

            HashSet<Type> infections;
            if (staticInfections.TryGetValue(serviceType, out infections))
            {
                foreach (Type infection in infections)
                {
                    CollectInfections(infection, results);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        /// <param name="released"></param>
        private void ReleaseImpl(IRunningContext runningContext, Type serviceType, HashSet<Type> released)
        {
            Logger.Start(String.Format("Service {0} release", serviceType.Name), "Service", "Service release");
            try
            {
                LifeSpanController controller;
                if (!controllers.TryGetValue(serviceType, out controller))
                {
                    throw new ServiceNotRegisteredException(serviceType);
                }

                controller.Release(runningContext);
                released.Add(serviceType);

                ReleaseStaticInfections(runningContext, serviceType, released);
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 释放静态影响服务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="serviceType"></param>
        /// <param name="released"></param>
        private void ReleaseStaticInfections(IRunningContext runningContext, Type serviceType, HashSet<Type> released)
        {
            HashSet<Type> infections;
            if (!staticInfections.TryGetValue(serviceType, out infections))
            {
                return;
            }

            foreach (Type infection in infections)
            {
                if (!released.Contains(infection))
                {
                    ReleaseImpl(runningContext, infection, released);
                }
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// 
        /// </summary>
        void IDisposable.Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 
        /// </summary>
        ~ServiceContainer()
        {
            Dispose(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    if (controllers != null)
                    {
                        foreach(LifeSpanController controller in controllers.Values)
                        {
                            ((IDisposable)controller).Dispose();
                        }
                        controllers = null;
                    }
                    staticRequires = null;
                    staticInfections = null;
                    serviceInfoCache = null;
                }

                // 释放非托管资源
                disposed = true;
            }
        }

        #endregion
    }
}