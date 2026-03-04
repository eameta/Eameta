using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Ea.Authorization;
using Ea.Concurrent;
using Ea.Data;
using Ea.Logging;
using Ea.Properties;
using Ea.Security;

namespace Ea.Extensive
{
    /// <summary>
    /// 插件管理器
    /// </summary>
    public sealed class AddinManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Dictionary<string, Addin> addins = new Dictionary<string, Addin>();
        private readonly Dictionary<string, Addin> assemblyNameToAddins = new Dictionary<string, Addin>();
        private readonly Dictionary<Comb, Addin> idToAddins = new Dictionary<Comb, Addin>();
        private readonly Dictionary<string, Addin> failures = new Dictionary<string, Addin>();
        private string hash;
        private readonly TimeSpan timeConsuming;

        private readonly KernelProperties properties;

        private readonly ConcurrentDirectoryManager concurrentDirectories;

        private readonly List<string> logs = new List<string>();
        private readonly string logFilePath;

        /// <summary>
        /// 插件管理器
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="properties"></param>
        /// <param name="minLoading">最小加载</param>
        internal AddinManager(Kernel kernel, KernelProperties properties, bool minLoading)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(properties);
#endif

            this.properties = properties;

            string logDirectory = this.properties.EraConfigLogsAddinsDirectory;
            logFilePath = Path.Combine(logDirectory, "Register.log");

            /*
             * 插件管理在初始化时可能发生异常，这时候如果直接抛出异常将导致平台无法顺利启动，
             * 所以考虑在不打断平台启动的前提下，将异常记录下来。
             * 比如：插件加载出错时，考虑切换为仅加载核心插件。
             */

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            InterceptLogger registerLogger = new InterceptLogger(Logger);
            Register(this.properties.ConfigurationSection.AddinSources, minLoading, registerLogger);
            stopwatch.Stop();
            timeConsuming = stopwatch.Elapsed;

            if (this.properties.ConfigurationSection.Debug)
            {
                //WriteDebug(registerLogger);
            }

            string concurrentDirectory = Path.Combine(this.properties.EraConfigAddinsDirectory, "conc_dirs");
            Util.EnsureDirectory(concurrentDirectory, false);
            concurrentDirectories = new ConcurrentDirectoryManager(concurrentDirectory);
        }

        #region 写入调试信息

        /// <summary>
        /// 写入调试信息
        /// </summary>
        /// <param name="logger"></param>
        private void WriteDebug(InterceptLogger logger)
        {
            string filePath = Path.Combine(properties.EraConfigAddinsDirectory, "Addins.txt");
            StringBuilder builder = new StringBuilder();
            foreach (Addin addin in Addins)
            {
                builder.AppendLine(addin.Assembly.FullName);
            }

            builder.AppendLine().AppendLine("=== logs ===").AppendLine(logger.ToString());

            File.WriteAllText(filePath, builder.ToString());
        }

        #endregion

        #region 注册插件

        /// <summary>
        /// 注册基础目录下的所有插件
        /// </summary>
        /// <param name="addinSources"></param>
        /// <param name="minLoading"></param>
        /// <param name="logger"></param>
        private void Register(IEnumerable<AddinSourceProperty> addinSources, bool minLoading, InterceptLogger logger)
        {
            Stopwatch globalStopwatch = new Stopwatch();
            globalStopwatch.Start();

            logger.Debug("Registering Addins.");

            string baseDirectory = Util.GetKernelAssemblyDirectory();

            Stopwatch level2Stopwatch = new Stopwatch();
            level2Stopwatch.Start();
            // 最小加载主要用于修正插件加载错误，由平台重新初始化插件管理器时传入本参数，只加载最少插件，避免发生错误
            Addin[] results = minLoading
                                        ? new AddinDetector(baseDirectory, addinSources, new AddinLoading(), properties.ConfigurationSection.Designable, properties.ConfigurationSection.Debug).Detect()
                                        : new AddinDetector(baseDirectory, addinSources, properties.AddinLoading, properties.ConfigurationSection.Designable, properties.ConfigurationSection.Debug).Detect();
            level2Stopwatch.Stop();
            logger.InfoFormat("Detect {0} addins, consume {1} ms.", results.Length, level2Stopwatch.Elapsed.TotalMilliseconds);

            // 任何一个插件加载失败都将导致整个加载失败，这时应记录日志并抛出异常
            try
            {
                foreach (Addin addin in results)
                {
                    Add(addin);
                }
            }
            catch (AddinLoadException ex)
            {
                logger.Fatal("Addin initialize failure.", ex);
                throw;
            }

            globalStopwatch.Stop();
            logger.InfoFormat("Detect and register {0} addins, consume {1} ms.", Addins.Count, globalStopwatch.Elapsed.TotalMilliseconds);
        }

        /// <summary>
        /// 初始化所有插件
        /// </summary>
        internal void Initialize()
        {
            Stopwatch level2Stopwatch = new Stopwatch();

            // 统计插件加载耗时
            level2Stopwatch.Start();
            Hasher hasher = new Hasher(HashType.Md5);
            // 任何一个插件加载失败都将导致整个加载失败，这时应记录日志并抛出异常
            try
            {
                HashSet<string> forecasts = properties.AddinLoading.Forecasts;
                foreach (Addin addin in addins.Values)
                {
                    forecasts.Add(addin.AssemblyName.Name);
                    try
                    {
                        addin.Initialize(Logger);

                        hasher.Write(addin.FileName);
                        hasher.Write(addin.AssemblyName.Version.ToString());
                    }
                    finally
                    {
                        forecasts.Remove(addin.AssemblyName.Name);
                    }
                }
            }
            catch (AddinLoadException ex)
            {
                Logger.Fatal("Addin initialize failure.", ex);
                throw;
            }
            finally
            {
                hasher.End();
                level2Stopwatch.Stop();
                Logger.InfoFormat("Initialize {0} addins, consume {1} ms.", Addins.Count, level2Stopwatch.Elapsed.TotalMilliseconds);
            }

            hash = hasher.GetHash(BinaryFormatType.Hex);
        }

        /// <summary>
        /// 加入插件
        /// </summary>
        /// <param name="addin"></param>
        private void Add(Addin addin)
        {
            // 以文件完全路径为标识的字典
            if (addins.ContainsKey(addin.FileName))
            {
                throw new AddinLoadException(Formatter.String(Resources.Ex_Ea_Extensive_AddinManager_AddinFileNameDuplicated, addin.FileName));
            }

            Addin existed;

            // 以AssemblyName为标识的字典
            string assemblyName = addin.AssemblyName.Name;
            if (assemblyNameToAddins.TryGetValue(assemblyName, out existed))
            {
                throw new AddinLoadException(Formatter.String(Resources.Ex_Ea_Extensive_AddinManager_AddinAssemblyDuplicated,
                                                                             addin.FileName,
                                                                             existed.FileName,
                                                                             assemblyName));
            }

            // 以Id为标识的字典
            if (idToAddins.TryGetValue(addin.Id, out existed))
            {
                throw new AddinLoadException(Formatter.String(Resources.Ex_Ea_Extensive_AddinManager_AddinIdDuplicated,
                                                                             addin.FileName,
                                                                             existed.FileName,
                                                                             addin.Id));
            }

            addins.Add(addin.FileName, addin);
            assemblyNameToAddins.Add(assemblyName, addin);
            idToAddins.Add(addin.Id, addin);
        }

        #endregion

        /// <summary>
        /// 环境属性
        /// </summary>
        internal KernelProperties Properties
        {
            get { return properties; }
        }

        /// <summary>
        /// 已加载插件的Hash值
        /// </summary>
        public string Hash
        {
            get => hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public bool Contains(Assembly assembly)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);
            return assemblyNameToAddins.ContainsKey(assembly.GetName().Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public Addin Get(Assembly assembly)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);
            return assemblyNameToAddins[assembly.GetName().Name];
        }

        /// <summary>
        /// 尝试获取指定程序集的插件
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="addin"></param>
        /// <returns></returns>
        public bool TryGet(Assembly assembly, out Addin addin)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);
            return assemblyNameToAddins.TryGetValue(assembly.GetName().Name, out addin);
        }

        /// <summary>
        /// 尝试获取指定名称程序集对应的插件（Assembly的短名，不含扩展名）
        /// </summary>
        /// <param name="assemblyName"></param>
        /// <param name="addin"></param>
        /// <returns></returns>
        public bool TryGet(string assemblyName, out Addin addin)
        {
            ArgumentValidation.CheckNull(nameof(assemblyName), assemblyName);
            return assemblyNameToAddins.TryGetValue(assemblyName, out addin);
        }

        /// <summary>
        /// 尝试获取指定标识的插件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="addin"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Addin addin)
        {
            return idToAddins.TryGetValue(id, out addin);
        }

        /// <summary>
        /// 调用默认构造函数创建对象
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public object CreateInstance(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return Activator.CreateInstance(type);
        }

        /// <summary>
        /// 是否处于单元测试之下
        /// </summary>
        public bool UnitTest
        {
            get { return Properties.ConfigurationSection.UnitTest; }
        }

        /// <summary>
        /// 有效插件集合
        /// </summary>
        public ICollection<Addin> Addins
        {
            get { return addins.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <returns></returns>
        public IEnumerable<Addin> GetAddins(AddinTypes addinTypes)
        {
            List<Addin> results = new List<Addin>();
            foreach (Addin addin in addins.Values)
            {
                results.Add(addin);
            }
            return addins.Values.Where(addin => (addin.AddinTypes & addinTypes) > 0);
        }

        /// <summary>
        /// 插件注册总耗时
        /// </summary>
        public TimeSpan TimeConsuming
        {
            get { return timeConsuming; }
        }

        /// <summary>
        /// 无效插件集合
        /// </summary>
        public ICollection<Addin> Failures
        {
            get { return failures.Values; }
        }

        /// <summary>
        /// 日志信息
        /// </summary>
        public ICollection<string> Logs
        {
            get { return logs.AsReadOnly(); }
        }

        /// <summary>
        /// 通过插件对应的 <see cref="Assembly"/> 名称来获取插件
        /// </summary>
        /// <param name="assemblyName"></param>
        /// <returns></returns>
        public Addin GetByAssemblyName(string assemblyName)
        {
            ArgumentValidation.CheckEmpty(assemblyName, nameof(assemblyName));

            Addin addin;
            if (!assemblyNameToAddins.TryGetValue(assemblyName, out addin))
            {
                throw new AddinLoadException(Formatter.String(Resources.Ex_Ea_Extensive_AddinManager_NotFoundByAssemblyName, assemblyName));
            }
            return addin;
        }

        /// <summary>
        /// 可并发的目录管理器
        /// </summary>
        public ConcurrentDirectoryManager ConcurrentDirectories
        {
            get { return concurrentDirectories; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();

            List<Addin> sortedAddins = new List<Addin>(addins.Values);
            sortedAddins.Sort(delegate(Addin addin1, Addin addin2) { return String.Compare(addin1.FileName, addin2.FileName, true, CultureInfo.InvariantCulture); });

            builder.AppendLine("======= General =======")
                .AppendFormat("Time consuming: {0}", Formatter.TimeSpanLocal(TimeConsuming, TimeUnit.Microsecond, 2));

            builder.AppendLine().AppendLine("======= Addins =======");
            foreach(Addin addin in sortedAddins)
            {
                builder.Append("#").Append(addin.AssemblyName.FullName).Append("# [").Append(addin.Id).AppendLine("]")
                    .Append("    (").Append(addin.AddinTypes).Append(")").AppendLine(addin.FileName);
            }

            builder.AppendLine().AppendLine("======= Failures =======");
            foreach (Addin addin in failures.Values)
            {
                builder.Append("#").Append(addin.FileName).AppendLine("#")
                    .Append("    ").Append(addin.ExceptionMessage);
            }

            builder.AppendLine().AppendLine("======= logs =======");
            foreach(string log in logs)
            {
                builder.AppendLine(log);
            }

            builder.AppendLine().AppendLine("======= Register Log File =======")
                .AppendLine(logFilePath);
            if (File.Exists(logFilePath))
            {
                builder.AppendLine(File.ReadAllText(logFilePath));
            }

            return builder.ToString();
        }

        #region 缓存文件操作

        /// <summary>
        /// 获取缓存路径
        /// </summary>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        public string GetCachePath(string relativePath)
        {
            return Path.Combine(properties.EraConfigAddinsDirectory, relativePath);
        }

        /// <summary>
        /// 获取缓存文件夹路径
        /// </summary>
        /// <param name="localName"></param>
        internal string GetCacheDirectory(string localName)
        {
            return Path.Combine(properties.EraConfigAddinsDirectory, localName);
        }

        /// <summary>
        /// 确保存在缓存文件夹
        /// </summary>
        /// <param name="localName"></param>
        internal void EnsureCacheDirectory(string localName)
        {
            string path = GetCacheDirectory(localName);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        #endregion
    }
}