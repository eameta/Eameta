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
using System.Collections.Concurrent;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Ea.Caching;
using Ea.Caching.Memory;
using Ea.Concurrent;
using Ea.Customization.Configuration;
using Ea.Deployment;
using Ea.Extensive;
using Ea.Globalization;
using Ea.Logging;
using Ea.Meta;
using Ea.Properties;
using Ea.Service;
using Ea.UI;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Kernel : IDisposable
    {
        /// <summary>
        /// 重试间隔时间（秒）：内核状态有错时，间隔多少时间后重新尝试启动内核
        /// </summary>
        private const int RETRY_INTERVAL = 180;

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        // 当前内核
        private static volatile Kernel current;
        // 正在准备中的内核
        private static volatile Kernel preparing;
        // 正在准备中的线程标识符
        private static volatile int preparingThread;

        /// <summary>
        /// 判断编译是否为debug
        /// </summary>
#if DEBUG
        public static readonly bool IsDebugBuild = true;
#else
        public static readonly bool IsDebugBuild = false;
#endif
        private static readonly Version version = GetVersion();

        private bool disposed;
        private readonly KernelProperties properties;
        private readonly TimeSpan timeConsuming;
        private readonly StartupSettingsManager startupSettings;
        private readonly AddinManager addinManager;
        private readonly ExtensionManager extensionManager;
        private readonly ResourceManager resourceManager;
        private readonly IServiceContainer serviceContainer;
        private readonly AnyByteArrayCache eraConfigCache;
        private readonly ShadowCopyManager shadowCopyManager;
        private readonly string exceptionLogDirectory;
        private readonly TemporaryDirectoryManager tempDir;
        private readonly Ea.Upload.ChunkedUploadManager chunkedUploadManager;
        private readonly ThumbManager thumbDir;
        private readonly ITaggedCache dataCache;
        private readonly Plain plain;
        private readonly ConcurrentObjectPool concurrentObjectPool;
        private readonly ConcurrentDictionary<Type, Comb> typeIdCache;
        private readonly EaConfigurationManager configurationManager;

        private int preparingCount;
        private IHttpClientFactory httpClientFactory;

        #region 静态方法和属性

        /// <summary>
        /// 
        /// </summary>
        static Kernel()
        {
            // 编码处理
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        /// <summary>
        /// 产品名（和数字身份证书的产品名对应）
        /// </summary>
        public static string ProductKey
        {
            get => "eameta";
        }

        /// <summary>
        /// 软件名
        /// </summary>
        public static string SoftwareName
        {
            get => "易元中间件平台";
        }

        /// <summary>
        /// 软件名(英文)
        /// </summary>
        public static string SoftwareEnglishName
        {
            get => "Eameta Middleware Platform";
        }

        /// <summary>
        /// 软件版本
        /// </summary>
        public static Version Version
        {
            get { return version; }
        }

        /// <summary>
        /// 进程标识
        /// </summary>
        public static int ProcessId
        {
            get { return Environment.ProcessId; }
        }

        #region 当前内核

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// <para>这里的写法不同的一般的单例写法，因为考虑了在内核启动阶段，在启动方法中调用当前内核实例的情况：
        /// 这种情况下并不视为循环依赖，而是返回尚在准备阶段的内核。</para>
        /// </remarks>
        private static Kernel Current
        {
            get
            {
                Kernel local = current;
                if (local != null)
                {
                    if (local.Status == KernelStatus.Error && (DateTimeOffset.Now - local.StartingTime).TotalSeconds > RETRY_INTERVAL)
                    {
                        // 释放错误的实例，尝试从错误中恢复
                        local.Properties.ClearKernelStatus();
                        local.Release(false);
                    }
                }

                if (current == null)
                {
                    lock (typeof(Kernel))
                    {
                        if (current == null)
                        {
                            // 同一线程多次进入本方法被视为循环依赖。
                            // 例外是在内核启动阶段，启动方法可能又会获取当前内核实例，这时应允许返回已初始化但尚在启动中的内核。
                            // 当内核启动结束后，例外取消。
                            if (preparingThread == Environment.CurrentManagedThreadId)
                            {
                                Kernel kernel;
                                if ((kernel = preparing) != null)
                                {
                                    // 处理例外，本静态属性可能会重复进入，造成死循环，所以这里进行判断。
                                    // 如果是同一线程重复进入，则返回已初始化但尚在启动中的内核。
                                    return kernel;
                                }

                                // 发生循环依赖，非初始化期间重复进入本方法。
                                // 获取当前调用堆栈，一并写入到异常中，方便排错
                                EaException exception = new EaException(Resources.Ex_Ea_Kernel_Create_CircularReference);
                                Logger.Fatal(Resources.Ex_Ea_Kernel_Create_CircularReference, exception);
                                throw exception;
                            }
                            preparingThread = Environment.CurrentManagedThreadId;

                            Stopwatch kernelSetupStopwatch = new Stopwatch();
                            kernelSetupStopwatch.Start();
                            Logger.Start("Kernel Creation", "Kernel");
                            try
                            {
                                // 内核创建次数
                                int creatingCount = 0;
                                do
                                {
                                    if (preparing == null)
                                    {
                                        preparing = CreateKernel(creatingCount);
                                    }

                                    // 仅当内核状态为初始态时，才进行启动。
                                    // 如果内核处于错误状态时，不进行启动。
                                    // 同样，内核处于正常状态时，也不进行启动。
                                    if (preparing.Status != KernelStatus.Initial)
                                    {
                                        if (preparing.Status == KernelStatus.Error || preparing.Status == KernelStatus.Fatal)
                                        {
                                            Logger.Warn(string.Format("Kernel's status is {0}, skip preparation.", preparing.Status));
                                        }
                                        break;
                                    }

                                    // 运行内核启动
                                    KernelPreparer preparer = new KernelPreparer(preparing);
                                    try
                                    {
                                        creatingCount++;
                                        preparer.Prepare();
                                        if (Logger.IsInfoEnabled)
                                        {
                                            Logger.InfoFormat("Kernel prepared {0} time.", creatingCount);
                                        }
                                        preparing.Properties.ChangeKernelStatus(KernelStatus.Normal, KernelErrorType.None, null, null);
                                        // 正常启动退出
                                        break;
                                    }
                                    catch(KernelErrorException ex)
                                    {
                                        // 判断是否是致命错误，比如：数据库连接未设置，或数据库连接两次失败等
                                        if (ex.ErrorType == KernelErrorType.DbConnNull
                                            || (ex.ErrorType == KernelErrorType.DbConnFail && preparing.Properties.KernelPreviousErrorType == KernelErrorType.DbConnFail))
                                        {
                                            // 升级为致命异常
                                            Logger.Fatal($"Kernel fatal error({ex.ErrorType}).", ex);
                                            preparing.Properties.ChangeKernelStatus(KernelStatus.Fatal, ex.ErrorType, ex.Message, EaException.MessageAndStack(ex));
                                        }
                                        else
                                        {
                                            Logger.Error($"Kernel error({ex.ErrorType}).", ex);
                                            preparing.Properties.ChangeKernelStatus(KernelStatus.Error, ex.ErrorType, ex.Message, EaException.MessageAndStack(ex));
                                        }
                                        break;
                                    }
                                    catch (KernelPrepareException ex)
                                    {
                                        Logger.Warn("Kernel preparing exception.", ex);

                                        // 这种特殊的异常用于重新运行准备内核启动动作
                                        // 累加重启的数量

                                        // 重新创建内核
                                        if (ex.RenewKernel)
                                        {
                                            Logger.Warn("Kernel renew.", ex);
                                            Kernel disposing = preparing;
                                            // 注意：这里应先回收掉旧的内核，然后才创建新内核。
                                            // 因为有些事件（比如：OnAssemblyResolve事件应先注销掉，否则可能错误触发）
                                            disposing.Dispose();
                                            preparing = CreateKernel(creatingCount);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Logger.Error("Kernel prepare error.", ex);
                                        preparing.Properties.ChangeKernelStatus(KernelStatus.Error, KernelErrorType.Other, ex.Message, EaException.MessageAndStack(ex));
                                    }
                                } while (creatingCount < 10);

                                preparing.preparingCount = creatingCount;
                                current = preparing;

                                kernelSetupStopwatch.Stop();
                                Logger.InfoFormat("Kernel's setup has completed (including preparing {0} times), consuming {1} ms.", creatingCount, kernelSetupStopwatch.ElapsedMilliseconds);
                            }
                            finally
                            {
                                Logger.Stop();
                                preparing = null;
                                preparingThread = 0;
                            }
                        }
                        return current;
                    }
                }
                return current;
            }
        }

        /// <summary>
        /// 创建内核，因为只在锁定方法内被调用，所以暂不需要锁定
        /// </summary>
        /// <param name="preparingCount"></param>
        /// <returns></returns>
        private static Kernel CreateKernel(int preparingCount)
        {
            Logger.Start("New Kernel");
            try
            {
                KernelProperties properties = KernelProperties.Create();
                while (KernelPropertiesLifeSpanController.Instance.Contains(properties))
                {
                    Thread.Sleep(1);
                    properties = KernelProperties.Create();
                };
                KernelPropertiesLifeSpanController.Instance.Register(properties);
                LogContext.SetCurrent(properties);
                Logger.Info($"Kernel create #{preparingCount}. (v{Version})");

                return new Kernel(properties);
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 释放当前内核
        /// </summary>
        /// <param name="renewEra"></param>
        public static void ReleaseCurrent(bool renewEra)
        {
            lock (typeof(Kernel))
            {
                Kernel temp = current;
                if (temp != null)
                {
                    temp.Release(renewEra);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static void DisposeCurrent()
        {
            lock (typeof(Kernel))
            {
                Kernel temp = current;
                current = null;
                temp?.Dispose();
            }
        }

        #endregion

        #region 运行上下文相关方法

        /// <summary>
        /// 创建运行上下文
        /// </summary>
        /// <returns></returns>
        public static IRunningContext CreateRunningContext()
        {
            return CreateRunningContext(Current, null);
        }

        /// <summary>
        /// 创建运行上下文
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        public static IRunningContext CreateRunningContext(string comment)
        {
            return CreateRunningContext(Current, comment);
        }

        /// <summary>
        /// 创建运行上下文
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        internal static IRunningContext CreateRunningContext(Kernel kernel, string comment)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            return new RunningContext(kernel, comment);
        }

        #endregion

        /// <summary>
        /// 获取系统运行时间（WINAPI提供的DWORD，而被.NET转换为int，造成问题，这里进行修正），
        /// 注意：最大值大约为49.71天，之后会归零循环。
        /// </summary>
        /// <returns></returns>
        public static long GetSystemTicks()
        {
            return ((long)(uint)Environment.TickCount) * 10000;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="properties"></param>
        private Kernel(KernelProperties properties)
        {
            ArgumentValidation.CheckNull(nameof(properties), properties);

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            this.properties = properties;

            // 确保平台启动标识型日志目录生成
            Util.EnsureDirectory(properties.EraConfigLogsDirectory, false);
            shadowCopyManager = new ShadowCopyManager(this, properties);

            dataCache = new MemoryCache(20 * 1024 * 1024, 20000);

            // 每启动缓存目录
            Util.EnsureDirectory(properties.EachDirectory, false);

            // 每启动日志目录
            Util.EnsureDirectory(properties.EachLogsDirectory, false);

            // 内核级异常日志
            exceptionLogDirectory = Path.Combine(properties.EachLogsDirectory, "exception");
            Util.EnsureDirectory(exceptionLogDirectory, false);

            /*
             * AssemblyResolve事件应在Kernel销毁时注销掉，否则会造成内存泄漏。
             * 一个有趣的现象和推测：
             * 系统似乎会记住旧的AssemblyResolve解析的结果，如果旧的AssemblyResolve没有注销，
             * 当相同的解析请求发生时，系统会直接使用上次的结果。估计是缓存了上次的结果。
             * 而且，异常结果的优先级很高，如果上次的结果是异常，则系统不会再调用后面注册的事件。
             */
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;

            // 确保生成配置及标识型缓存目录
            Util.EnsureDirectory(properties.EraConfigDirectory, false);

            // 缓存
            try
            {
                eraConfigCache = new AnyByteArrayCache(Path.Combine(properties.EraConfigDirectory, "Cache.db"));
            }
            catch(IOException)
            {
                // 文件被锁，改用另一个文件名，避开被锁的文件
                eraConfigCache = new AnyByteArrayCache(Path.Combine(properties.EraConfigDirectory, $"Cache_{Environment.ProcessId}.db"));
            }

            startupSettings = new StartupSettingsManager(this);

            try
            {
                addinManager = new AddinManager(this, properties, false);
                addinManager.Initialize();
            }
            catch (AddinLoadException ex)
            {
                // 捕捉插件加载错误，尝试修正
                Logger.Fatal("Fail to initial AddinManager.", ex);
                addinManager = new AddinManager(this, properties, true);
                addinManager.Initialize();
                properties.ChangeKernelStatus(KernelStatus.Error, KernelErrorType.Other, ex.Message, EaException.MessageAndStack(ex));
            }

            extensionManager = new ExtensionManager(this);

            tempDir = new TemporaryDirectoryManager(properties.TempDirectory);
            chunkedUploadManager = new Ea.Upload.ChunkedUploadManager(properties.TempDirectory);
            thumbDir = new ThumbManager(properties.ThumbDirectory);
            concurrentObjectPool = new ConcurrentObjectPool();
            typeIdCache = new ConcurrentDictionary<Type, Comb>();
            plain = new Plain(this);

            resourceManager = new ResourceManager(this);
            configurationManager = new EaConfigurationManager(properties);

            // 创建服务容器
            Stopwatch serviceContainerStopwatch = new Stopwatch();
            serviceContainerStopwatch.Start();
            serviceContainer = new ServiceContainer();
            foreach (Type serviceImplementType in extensionManager.Get(ExtensionExpression.AttributeConcreteClass(typeof(IService), typeof(ServiceAttribute), false)).Types)
            {
                ServiceAttribute serviceAttribute = (ServiceAttribute)serviceImplementType.GetCustomAttributes(typeof(ServiceAttribute), false)[0];
                serviceContainer.Register(serviceAttribute.ServiceType, serviceImplementType, serviceAttribute.Requires);
            }
            serviceContainerStopwatch.Stop();
            Logger.InfoFormat("Register {0} service, consume {1} ms.", serviceContainer.Count, serviceContainerStopwatch.ElapsedMilliseconds);

            stopwatch.Stop();
            timeConsuming = stopwatch.Elapsed;
            Logger.InfoFormat("Kernel created, consume {0} ms.", timeConsuming.TotalMilliseconds);

            // 异步执行清理
            Task.Run(() =>
            {
                properties.ClearHistoricalDir();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        public KernelProperties Properties
        {
            get { return properties; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTimeOffset StartingTime
        {
            get { return Properties.StartingTime; }
        }

        /// <summary>
        /// 状态
        /// </summary>
        public KernelStatus Status
        {
            get { return Properties.KernelStatus; }
        }

        /// <summary>
        /// 错误类型
        /// </summary>
        public KernelErrorType ErrorType
        {
            get { return Properties.KernelErrorType; }
        }

        /// <summary>
        /// 错误简介
        /// </summary>
        public string ErrorBrief
        {
            get { return Properties.KernelErrorBrief; }
        }

        /// <summary>
        /// 状态详情
        /// </summary>
        public string ErrorDetail
        {
            get { return Properties.KernelErrorDetail; }
        }

        /// <summary>
        /// 准备次数
        /// </summary>
        public int PreparingCount
        {
            get { return preparingCount; }
        }

        /// <summary>
        /// 纪元与配置下的缓存
        /// </summary>
        public AnyByteArrayCache EraConfigCache
        {
            get => eraConfigCache;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static Version GetVersion()
        {
            return Util.GetVersion(typeof(Kernel).Assembly);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        private Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            Logger.DebugFormat("OnAssemblyResolve \"{0}\".", args.Name);
            try
            {
                AssemblyName assemblyName = new AssemblyName(args.Name);

                foreach (AddinSourceProperty source in properties.ConfigurationSection.AddinSources)
                {
                    string path = Path.Combine(source.GetDirectoryFullPath(), assemblyName.Name + ".dll");
                    if (!File.Exists(path))
                    {
                        continue;
                    }

                    // 处理预报中的插件加载，包括插件以及插件依赖的第三方程序集
                    if (properties.AddinLoading.Forecasts.Contains(assemblyName.Name))
                    {
                        string assemblyPath = shadowCopyManager.Ensure(assemblyName.Name, path);
                        Logger.DebugFormat("OnAssemblyResolve \"{0}\", Path = \"{1}\".", args.Name, assemblyPath);
                        return Assembly.LoadFrom(assemblyPath);
                    }
                }

                // 加载失败，记录日志
                StackTrace stackTrace = new StackTrace(true);
                if (!IsIgnore(assemblyName))
                {
                    Logger.WarnFormat(@"OnAssemblyResolve ""{0}"" failed, because it's not found in all addin sources.{1}{2}", args.Name, Environment.NewLine, Util.Log(stackTrace, null, true));
                }

                return null;
            }
            catch (Exception ex)
            {
                // 记录异常
                Logger.Fatal(String.Format("OnAssemblyResolve \"{0}\" exception.", args.Name), ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assemblyName"></param>
        /// <returns></returns>
        private static bool IsIgnore(AssemblyName assemblyName)
        {
            // 忽略Serilog和NLog
            // 忽略资源加载
            if (assemblyName.Name.EndsWith(".resources")
                || !assemblyName.Name.StartsWith("Ea."))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 平台启动耗时
        /// </summary>
        public TimeSpan TimeConsuming
        {
            get { return timeConsuming; }
        }

        /// <summary>
        /// 启动设置管理器（即需要在平台启动时加载使用的设置）
        /// </summary>
        public StartupSettingsManager StartupSettings
        {
            get { return startupSettings; }
        }

        /// <summary>
        /// 平台证书
        /// </summary>
        public DigitalIdentityCredential Credential
        {
            get => Properties.Credential.Credential;
        }

        /// <summary>
        /// 是否可设计
        /// </summary>
        public bool Designable
        {
            get => Properties.ConfigurationSection.Designable;
        }

        /// <summary>
        /// 设计等级（当前可写的元数据存储类型；None 表示设计功能不可用）
        /// </summary>
        public MetaStoreType DesignStoreType
        {
            get
            {
                // 内核构造早期配置管理器尚未创建，按不可设计处理
                if (configurationManager == null)
                {
                    return MetaStoreType.None;
                }
                return KernelConfiguration.GetCurrent(this).GetDesignStoreType();
            }
        }

        /// <summary>
        /// 设计等级对应的元模型来源
        /// </summary>
        public MetaModelSource DesignModelSource
        {
            get { return MetaUtil.ToModelSource(DesignStoreType); }
        }

        /// <summary>
        /// 设计功能是否可用（基本配置开启设计且存在可写设计等级）
        /// </summary>
        public bool DesignAvailable
        {
            get { return Designable && DesignStoreType != MetaStoreType.None; }
        }

        /// <summary>
        /// 插件管理器
        /// </summary>
        public AddinManager Addin
        {
            get { return addinManager; }
        }

        /// <summary>
        /// 扩展管理器
        /// </summary>
        public ExtensionManager Extension
        {
            get { return extensionManager; }
        }

        /// <summary>
        /// 资源管理器
        /// </summary>
        public ResourceManager Resource
        {
            get { return resourceManager; }
        }

        /// <summary>
        /// 配置管理器
        /// </summary>
        public EaConfigurationManager Configuration
        {
            get { return configurationManager; }
        }

        /// <summary>
        /// 服务
        /// </summary>
        public IServiceContainer Services
        {
            get { return serviceContainer; }
        }

        /// <summary>
        /// 临时目录管理器
        /// </summary>
        public TemporaryDirectoryManager TempDir
        {
            get { return tempDir; }
        }

        /// <summary>
        /// 分片上传会话管理器
        /// </summary>
        public Ea.Upload.ChunkedUploadManager ChunkedUploads
        {
            get { return chunkedUploadManager; }
        }

        /// <summary>
        /// 缩略图管理器
        /// </summary>
        public ThumbManager ThumbDir
        {
            get { return thumbDir; }
        }

        /// <summary>
        /// 简单序列化器
        /// </summary>
        public Plain Plain
        {
            get { return plain; }
        }

        /// <summary>
        /// 数据缓存（支持标签的数据缓存，用于缓存数据库的数据）
        /// </summary>
        public ITaggedCache DataCache
        {
            get { return dataCache; }
        }

        /// <summary>
        /// 并发对象池
        /// </summary>
        public ConcurrentObjectPool ObjectPool
        {
            get { return concurrentObjectPool; }
        }

        /// <summary>
        /// 跳过（忽略）元模型错误
        /// </summary>
        public bool SkipMetaError
        {
            get { return properties.ConfigurationSection.SkipMetaError; }
        }

        /// <summary>
        /// 预热内核，用于加快系统初次使用的速度
        /// </summary>
        public void Preheat()
        {
        }

        #region HttpClient相关方法

        /// <summary>
        /// 
        /// </summary>
        public IHttpClientFactory HttpClientFactory
        {
            get => httpClientFactory;
            set
            {
                if (httpClientFactory != null)
                {
                    // 没有必要重复赋值
                    return;
                }
                httpClientFactory = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public HttpClient CreateHttpClient()
        {
            if (httpClientFactory == null)
            {
                throw new CodeException("HttpClientFactory is not set, it can't create HttpClient.");
            }
            return httpClientFactory.CreateClient(ProductKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public HttpClient CreateHttpClient(string name)
        {
            if (httpClientFactory == null)
            {
                throw new CodeException("HttpClientFactory is not set, it can't create HttpClient.");
            }
            return httpClientFactory.CreateClient(name);
        }

        #endregion

        #region 获取类型唯一标识

        /// <summary>
        /// 获取类型唯一标识
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public Comb GetTypeId(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }
            return InternalGetTypeId(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public Comb GetTypeId<T>()
        {
            return InternalGetTypeId(typeof(T));
        }

        /// <summary>
        /// 获取类型唯一标识
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal Comb InternalGetTypeId(Type type)
        {
            return typeIdCache.GetOrAdd(type, delegate { return Util.GetTypeFixedId(type); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public bool TryGetTypeId(Type type, out Comb typeId)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }
            return InternalTryGetTypeId(type, out typeId);
        }

        /// <summary>
        /// 获取类型唯一标识
        /// </summary>
        /// <param name="type"></param>
        /// <param name="typeId"></param>
        /// <returns></returns>
        internal bool InternalTryGetTypeId(Type type, out Comb typeId)
        {
            typeId = typeIdCache.GetOrAdd(type, delegate
            {
                Comb value;
                if (Util.TryGetTypeFixedId(type, out value))
                {
                    return value;
                }
                else
                {
                    return Comb.Empty;
                }
            });
            return typeId != Comb.Empty;
        }

        #endregion

        #region 创建实例

        /// <summary>
        /// 创建实例
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public object CreateInstance(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            return InternalCreateInstance(type);
        }

        /// <summary>
        /// 创建实例
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public T CreateInstance<T>(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            return (T)InternalCreateInstance(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal object InternalCreateInstance(Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif

            ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null);
            if (constructorInfo == null)
            {
                throw new EaException(String.Format("类型“{0}”没有默认构造函数，不能以无参方式创建实例。", type));
            }

            return constructorInfo.Invoke(new object[0]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool HasEmptyConstructor(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            return type.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null) != null;
        }

        #endregion

        #region 版本相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetApplicationPackageExtension()
        {
            return ApplicationPackage.EXTENSION;
        }

        #endregion

        #region 释放内核

        /// <summary>
        /// 重置纪元时间
        /// </summary>
        public void NewEra()
        {
            lock (typeof(Kernel))
            {
                properties.EraManager.NewEra();
            }
        }

        /// <summary>
        /// 释放内核
        /// </summary>
        /// <param name="renewEra"></param>
        public void Release(bool renewEra)
        {
            lock (typeof(Kernel))
            {
                if (renewEra)
                {
                    properties.EraManager.NewEra();
                }

                // 正在准备内核时，忽略本次释放动作
                if (preparing != null)
                {
                    return;
                }

                current = null;
                Dispose();
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~Kernel()
        {
            Dispose(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposed)
            {
                return;
            }

            Logger.Info("Kernel Dispose.");
            if (disposing)
            {
                Logger.Info("Kernel Disposing.");

                // 
                eraConfigCache?.Dispose();

                // 回收所有服务
                if (serviceContainer != null)
                {
                    serviceContainer.Dispose();
                }

                // 回收ConcurrentObjectPool
                concurrentObjectPool.Dispose();
            }

            // 清理废弃的文件夹，如果不是当前文件夹，一律清除
            KernelPropertiesLifeSpanController.Instance.Unregister(properties);

            // 这里应注销掉事件，否则会造成内存泄漏
            AppDomain.CurrentDomain.AssemblyResolve -= OnAssemblyResolve;

            disposed = true;
            Logger.Info("Kernel Disposed.");
        }

        #endregion
    }
}