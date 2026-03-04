using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExtensionManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private const string CACHE_DIRECTORY_NAME = "extension";
        private const string COMMENT = "#";
        private const char COMMENT_CHAR = '#';

        private const string CACHE_FILE_EXTENSION = ".txt";
        private const string LOG_FILE_EXTENSION = ".log.txt";

        private readonly Kernel kernel;
        private readonly ConcurrentDictionary<string, Lazy<Extension>> cache = new ConcurrentDictionary<string, Lazy<Extension>>();
        private readonly string currentCacheDirectory;

        /// <summary>
        /// 扩展管理器
        /// </summary>
        /// <param name="kernel"></param>
        public ExtensionManager(Kernel kernel)
        {
            this.kernel = kernel;
            currentCacheDirectory = kernel.Addin.GetCacheDirectory(CACHE_DIRECTORY_NAME);
        }

        /// <summary>
        /// 获取表达式对应的扩展
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public Extension Get(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            return InternalGet(AddinTypes.All, expression);
        }

        /// <summary>
        /// 获取表达式对应的扩展
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public Extension Get(AddinTypes addinTypes, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            return InternalGet(addinTypes, expression);
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension SimpleClass(AddinTypes addinTypes, params Type[] baseTypes)
        {
            return InternalGet(addinTypes, ExtensionExpression.SimpleClass(baseTypes));
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension SimpleClass(params Type[] baseTypes)
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.SimpleClass(baseTypes));
        }

        /// <summary>
        /// 非虚的具有缺省构造函数的且实现了指定类型的类型（多个类型为或者关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension SimpleClassOr(params Type[] baseTypes)
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.SimpleClassOr(baseTypes));
        }

        /// <summary>
        /// 非虚的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension ConcreteClass(AddinTypes addinTypes, params Type[] baseTypes)
        {
            return InternalGet(addinTypes, ExtensionExpression.ConcreteClass(baseTypes));
        }

        /// <summary>
        /// 非虚的且实现了指定类型的类型（多个类型为与关系）
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <returns></returns>
        public Extension ConcreteClass(params Type[] baseTypes)
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.ConcreteClass(baseTypes));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        private Extension InternalGet(AddinTypes addinTypes, Expression expression)
        {
#if DEBUG
            Debug.AssertIsNotNull(expression);
#endif
            string expressionText = expression.ToString();
            var lazyExtension = cache.GetOrAdd(expressionText, key => new Lazy<Extension>(() => Load(addinTypes, expression, key),
                LazyThreadSafetyMode.ExecutionAndPublication));
            return lazyExtension.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ICollection<T> CreateInstances<T>(AddinTypes addinTypes)
        {
            return InternalGet(addinTypes, ExtensionExpression.SimpleClass(typeof (T))).CreateInstances<T>(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ICollection<T> CreateInstances<T>()
        {
            return InternalGet(AddinTypes.All, ExtensionExpression.SimpleClass(typeof (T))).CreateInstances<T>(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Extension> AllExtensions()
        {
            var extensions = new List<Extension>();
            foreach (var lazy in cache.Values)
            {
                if (lazy.IsValueCreated)
                {
                    extensions.Add(lazy.Value);
                }
            }
            return extensions;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return cache.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TimeSpan GetTimeConsuming()
        {
            TimeSpan timeConsuming = new TimeSpan();
            foreach (var lazy in cache.Values)
            {
                if (lazy.IsValueCreated)
                {
                    timeConsuming += lazy.Value.TimeConsuming;
                }
            }
            return timeConsuming;
        }

        /// <summary>
        /// 载入扩展信息（从缓存文件或直接分析得到）
        /// </summary>
        /// <param name="addinTypes"></param>
        /// <param name="expression"></param>
        /// <param name="expressionText"></param>
        /// <returns></returns>
        private Extension Load(AddinTypes addinTypes, Expression expression, string expressionText)
        {
            Logger.Start(string.Format("Load Extension \"{0}\"", expressionText), "Load Extension");

            try
            {
                Extension extension;

                string cacheFileNameWithoutExtension = GetCacheFileNameWithoutExtension(expressionText);
                string cacheFileName = cacheFileNameWithoutExtension + CACHE_FILE_EXTENSION;

                // 尝试从缓存文件中读取
                if (TryLoadFromCache(expressionText, cacheFileName, out extension))
                {
                    return extension;
                }

                // 直接反射查找，并记录耗时
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                List<Type> types = new ExtensionFinder(kernel.Addin, addinTypes).Find(expression);
                stopwatch.Stop();

                extension = new Extension(expressionText, types, false, stopwatch.Elapsed);
                string logFileName = cacheFileNameWithoutExtension + LOG_FILE_EXTENSION;

                // 异步保存到缓存，不阻塞当前线程
                Task.Run(() => SaveToCache(cacheFileName, logFileName, extension, stopwatch.Elapsed));

                return extension;
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 尝试从缓存文件中载入
        /// </summary>
        /// <param name="expressionText"></param>
        /// <param name="fileName"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        private bool TryLoadFromCache(string expressionText, string fileName, out Extension extension)
        {
            /*
             * 从缓存中载入应考虑到反射方式获取类型的方法GetType()的效率问题，
             * 如果结果集很大，这样获取类型还不如直接反射计算的速度快。
             * 正确的方式是动态调优，或缓存或直接反射，采用速度快的一种方式。
             * 目前采取在插件载入时加载所有类型的方式在加快GetType()的效率。
             */
            Stopwatch stopwatch = Stopwatch.StartNew();

            AddinManager addinManager = kernel.Addin;
            var typeNames = new List<KeyValuePair<string, string>>();

            // 移除锁，使用文件存在性检查和异常处理
            if (!File.Exists(fileName))
            {
                extension = null;
                return false;
            }

            try
            {
                // 使用 FileShare.ReadWrite 允许并发读取
                using (var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var reader = new StreamReader(fileStream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Length == 0) continue;

                        string[] strings = line.Split(',');
                        if (strings.Length == 2)
                        {
                            typeNames.Add(new KeyValuePair<string, string>(strings[0], strings[1].Substring(1)));
                        }
                    }
                }
            }
            catch (IOException)
            {
                // 文件可能正在被写入，直接返回false进行重新计算
                extension = null;
                return false;
            }

            var types = new List<Type>();
            foreach (var typeName in typeNames)
            {
                Addin addin = addinManager.GetByAssemblyName(typeName.Value);
                types.Add(addin.GetType(typeName.Key, true));
            }

            stopwatch.Stop();
            extension = new Extension(expressionText, types, true, stopwatch.Elapsed);
            return true;
        }

        /// <summary>
        /// 保存到缓存文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="logFileName"></param>
        /// <param name="extension"></param>
        /// <param name="timeConsuming"></param>
        private void SaveToCache(string fileName, string logFileName, Extension extension, TimeSpan timeConsuming)
        {
            AddinManager addinManager = kernel.Addin;

            addinManager.EnsureCacheDirectory(CACHE_DIRECTORY_NAME);

            // 经过测试，二进制序列化的效率不如文本分析速度快。
            // 经过测试，当扩展结果很多时，使用缓存反而会让加载速度变慢，
            // 原因可能是使用GetType的速度问题。
            // 目前采用在初始化插件载入全部类型的方式来加快速度。
            WriteExtensionToFileAtomically(fileName, extension, false, TimeSpan.Zero);

            // 记录日志
            if (addinManager.Properties.ConfigurationSection.Debug)
            {
                WriteExtensionToFileAtomically(logFileName, extension, true, timeConsuming);
            }
        }

        /// <summary>
        /// 原子性地将扩展内容写入文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="extension"></param>
        /// <param name="log"></param>
        /// <param name="timeConsuming"></param>
        private static void WriteExtensionToFileAtomically(string fileName, Extension extension, bool log, TimeSpan timeConsuming)
        {
            // 先写入临时文件，然后原子性地重命名
            string tempFileName = fileName + ".tmp";

            try
            {
                using (var writer = new StreamWriter(tempFileName, false))
                {
                    WriteExtensionContent(writer, extension, log, timeConsuming);
                }

                // 原子性地替换文件（如果目标文件存在）
                if (File.Exists(fileName))
                {
                    File.Replace(tempFileName, fileName, null);
                }
                else
                {
                    File.Move(tempFileName, fileName);
                }
            }
            catch (IOException)
            {
                // 忽略IO异常，缓存写入失败不影响主要功能
                try { File.Delete(tempFileName); } catch { /* 忽略删除异常 */ }
            }
        }

        /// <summary>
        /// 写入扩展内容
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="extension"></param>
        /// <param name="log"></param>
        /// <param name="timeConsuming"></param>
        private static void WriteExtensionContent(TextWriter writer, Extension extension, bool log, TimeSpan timeConsuming)
        {
            // 开始记录日志
            if (log)
            {
                writer.WriteLine(new string(COMMENT_CHAR, 96));
                writer.WriteLine("{0} {1}", COMMENT, "This file is generated by system, and can not be modified.".ToUpper());
                writer.WriteLine("{0} {1}", COMMENT, extension.ExpressionText);
                writer.WriteLine("{0} {1}", COMMENT, DateTime.Now);
                writer.WriteLine("{0} Time Consuming: {1}", COMMENT, timeConsuming.TotalMilliseconds);

                StackTrace stackTrace = new StackTrace(true);
                Util.Log(writer, stackTrace, COMMENT + " ", true);

                writer.WriteLine(new string(COMMENT_CHAR, 96));
            }

            // 写入类型信息
            foreach (Type type in extension.Types)
            {
                writer.WriteLine("{0}, {1}", type.FullName, type.Assembly.GetName().Name);
            }

            writer.Flush();
        }

        /// <summary>
        /// 获取无扩展名的缓存文件全名
        /// </summary>
        /// <param name="expressionText"></param>
        /// <returns></returns>
        private string GetCacheFileNameWithoutExtension(string expressionText)
        {
            string fileName = HashUtil.Compute(expressionText, HashType.Sha1, BinaryFormatType.ZBase32);
            return Path.Combine(currentCacheDirectory, fileName);
        }
    }
}