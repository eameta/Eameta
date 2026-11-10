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

using Ea.Concurrent;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

namespace Ea.Service
{
    /// <summary>
    /// 服务生命期控制器
    /// </summary>
    internal sealed class LifeSpanController : IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Type serviceType;
        private readonly Type implementType;
        private readonly object syncLock = new object();
        private readonly ConcurrentInt32Counter allInvokeCounter = new ConcurrentInt32Counter();

        /// <summary>
        /// 等待重启完成的最长时间（毫秒）
        /// </summary>
        private const int RestartWaitTimeoutMilliseconds = 30000;

        private volatile ServiceWrapper serviceWrapper;
        private volatile int currentThreadId;
        private volatile int errorThreadId;
        /// <summary>
        /// 是否正在重启（释放后尚未重新启动）
        /// </summary>
        private volatile bool restarting;
        /// <summary>
        /// 正在执行重启的线程标识（用于重启线程自身放行）
        /// </summary>
        private volatile int restartingThreadId;
        private string errorMsg;
        private bool disposed;

        /// <summary>
        /// 服务生命期控制器
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="implementType"></param>
        internal LifeSpanController(Type serviceType, Type implementType)
        {
#if DEBUG
            Debug.AssertIsNotNull(serviceType);
            Debug.AssertIsNotNull(implementType);
#endif
            this.serviceType = serviceType;
            this.implementType = implementType;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ServiceType
        {
            get { return serviceType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ImplementType
        {
            get { return implementType; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ServiceWrapper Peep()
        {
            return serviceWrapper;
        }

        /// <summary>
        /// 重启服务（释放后重新启动）。重启期间其它线程的获取会等待本次重启完成。
        /// </summary>
        /// <param name="runningContext"></param>
        public void Restart(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            EnterRestart();
            try
            {
                Release(runningContext);
                EnsureGet(runningContext);
            }
            finally
            {
                ExitRestart();
            }
        }

        /// <summary>
        /// 进入重启状态。同一线程重入时直接放行。
        /// </summary>
        internal void EnterRestart()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            lock (syncLock)
            {
                while (restarting && restartingThreadId != threadId)
                {
                    if (!Monitor.Wait(syncLock, RestartWaitTimeoutMilliseconds))
                    {
                        throw new ServiceException($"等待服务“{serviceType.Name}”的重启超时。");
                    }
                }
                restarting = true;
                restartingThreadId = threadId;
            }
        }

        /// <summary>
        /// 退出重启状态，并唤醒等待的线程。
        /// </summary>
        internal void ExitRestart()
        {
            lock (syncLock)
            {
                restarting = false;
                restartingThreadId = 0;
                Monitor.PulseAll(syncLock);
            }
        }

        /// <summary>
        /// 等待重启完成。调用前必须已持有 syncLock。
        /// </summary>
        private void WaitWhileRestarting()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            while (restarting && restartingThreadId != threadId)
            {
                if (!Monitor.Wait(syncLock, RestartWaitTimeoutMilliseconds))
                {
                    throw new ServiceException($"等待服务“{serviceType.Name}”的重启超时。");
                }
            }
        }

        /// <summary>
        /// 调用次数
        /// </summary>
        public int AllInvokeCount
        {
            get { return allInvokeCounter.Value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ServiceWrapper EnsureGet(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            if (serviceWrapper == null)
            {
                lock (syncLock)
                {
                    // 服务正在重启时等待重启完成，避免与重启线程争抢启动
                    WaitWhileRestarting();
                    if (serviceWrapper == null)
                    {
                        int threadId = Thread.CurrentThread.ManagedThreadId;
                        if (currentThreadId == threadId)
                        {
                            // 同一线程多次调用本方法即可视为循环依赖，
                            // 即在创建服务过程中直接或间接调用了自身。
                            throw new ServiceCycleException(serviceType);
                        }
                        /*
                         * 锁定错误并跳过的方式存在问题，这里暂时删除
                         * 比如：表单配置后，重启相应服务时发生错误，配置回滚。但此时服务锁定了错误并跳过，导致服务仍然报错。并没有因为回滚而恢复正常
                        if (errorThreadId > 0 && threadId == errorThreadId)
                        {
                            throw new ServiceException(String.Format("Skip to start Service \"{0}\".", serviceType));
                        }*/

                        currentThreadId = threadId;
                        try
                        {
                            Stopwatch stopwatch = new Stopwatch();
                            stopwatch.Start();
                            Logger.InfoFormat("Service \"{0}\" is starting.", serviceType.Name);

                            serviceWrapper = Create(runningContext);
                            errorThreadId = 0;

                            stopwatch.Stop();
                            if (Logger.IsInfoEnabled)
                            {
                                Logger.InfoFormat("Service \"{0}\" is started, consume {1} ms, Implement Type = {2}",
                                    serviceType.Name,
                                    stopwatch.ElapsedMilliseconds,
                                    ImplementType);
                            }
                        }
                        catch(Exception ex)
                        {
                            errorThreadId = threadId;
                            errorMsg = ex.Message;
                            Logger.Error($"启动服务“{serviceType.Name}”时发生错误。", ex);
                            throw new ServiceException($"启动服务“{serviceType.Name}”时发生错误。", ex);
                        }
                        finally
                        {
                            currentThreadId = 0;
                        }
                    }
                }
            }
            allInvokeCounter.Increment();
            return serviceWrapper;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ServiceWrapper Create(IRunningContext runningContext)
        {
            IService instance = runningContext.Kernel.CreateInstance<IService>(implementType);
            // 暂存到运行上下文中，解决服务循环依赖的问题
            // 比如：侦听器使用了数据资源，启动侦听器服务时会初始化侦听器，初始化侦听器时会初始化数据资源，
            // 初始化数据资源时又会调用侦听器服务，这就导致循环依赖。
            // 通过暂存服务的方式，同一个运行上下文中可以取到正在初始化的服务，解决循环依赖问题。
            runningContext.SetObject(serviceType.FullName, instance);
            try
            {
                instance.Start(runningContext);
            }
            finally
            {
                runningContext.SetObject(serviceType.FullName, null);
            }
            return new ServiceWrapper(instance, instance.StartingErrMsg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Release(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            if (serviceWrapper != null)
            {
                lock (syncLock)
                {
                    // 服务正在重启时等待重启完成
                    WaitWhileRestarting();
                    if (serviceWrapper != null)
                    {
                        Logger.InfoFormat("Service {0} is stopping.", serviceType);
                        serviceWrapper.Service.Stop(runningContext);
                        Logger.InfoFormat("Service {0} has stopped.", serviceType);
                        serviceWrapper = null;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="staticRequires"></param>
        /// <returns></returns>
        internal ServiceInfo CreateInfo(HashSet<Type> staticRequires)
        {
            ServiceWrapper wrapper = serviceWrapper;
            if (wrapper == null)
            {
                return new ServiceInfo(serviceType, null, errorThreadId > 0 ? ServiceStatus.Error : ServiceStatus.None, staticRequires, AllInvokeCount, errorMsg);
            }
            return wrapper.CreteServiceInfo(serviceType, staticRequires, AllInvokeCount);
        }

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
        ~LifeSpanController()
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
                    serviceWrapper?.Dispose();
                }

                // 释放非托管资源
                disposed = true;
            }
        }
    }
}