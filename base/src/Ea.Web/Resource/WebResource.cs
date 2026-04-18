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
using System.IO;
using System.Reflection;
using System.Text;
using Ea.Concurrent;
using Ea.Debugging;
using Ea.Logging;
using Ea.Security;

namespace Ea.Web.Resource
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebResource
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IResourceReader reader;

        private ResourceCache cache;
        private volatile string cacheStamp;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <param name="contentType"></param>
        /// <param name="readerType">为空则使用默认读取</param>
        /// <param name="isVirtual"></param>
        internal WebResource(Kernel kernel, Assembly assembly, string resourceName, string contentType, Type readerType, bool isVirtual)
        {
            Debug.Assert(assembly != null);
            Debug.Assert(resourceName != null);
            Debug.Assert(contentType != null);

            Assembly = assembly;
            ResourceName = resourceName;
            ContentType = contentType;
            ReaderType = readerType;
            IsVirtual = isVirtual;

            Key = InternalBuildKey(Assembly, ResourceName);
            reader = ReaderType != null
                            ? kernel.CreateInstance<IResourceReader>(ReaderType)
                            : new Reader();
        }

        /// <summary>
        /// 
        /// </summary>
        public Assembly Assembly
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ResourceName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ContentType
        {
            get;
        }

        /// <summary>
        /// 唯一标识（用程序集名+资源名计算出的Hash值）
        /// </summary>
        public string Key
        {
            get;
        }

        /// <summary>
        /// 资源处理器类型
        /// </summary>
        public Type ReaderType
        {
            get;
        }

        /// <summary>
        /// 编码格式
        /// </summary>
        public Encoding Encoding
        {
            get => Encoding.UTF8;
        }

        /// <summary>
        /// 是否为虚拟资源
        /// </summary>
        public bool IsVirtual
        {
            get;
        }

        /// <summary>
        /// 压缩资源（没有则为空）
        /// </summary>
        public WebResource Compressed
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pathBase"></param>
        /// <returns></returns>
        public string GetUrl(IRunningContext runningContext, string pathBase)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            Kernel kernel = runningContext.Kernel;
            return UrlBuilder.Create<GetWebResource>(kernel)
                .Add(ResourceName, null)
                .Add(GetWebResource.PARAM_KEY, Key)
                .Add(InternalGetHash(runningContext), null)
                .ToAbsoluteUrl(runningContext, pathBase);
        }

        #region 读取资源本身内容（不包含资源的附加内容，如：子资源等）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal byte[] ReadManifestResourceBytes(Kernel kernel)
        {
            return ReadManifestResourceBytes(kernel, Assembly, ResourceName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        internal static byte[] ReadManifestResourceBytes(Kernel kernel, Assembly assembly, string resourceName)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(assembly);
            Debug.AssertIsNotNull(resourceName);
#endif

            if (WebConfigurationSection.GetCurrent().DebugResource)
            {
                // 调试情况下，直接读取源文件内容
                string sourceFilePath = GetSourceFilePath(kernel, assembly, resourceName, NullLogger.Instance);
                if (sourceFilePath != null)
                {
                    return File.ReadAllBytes(sourceFilePath);
                }
            }

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                return stream == null ? null : Util.ReadAllBytes(stream, 102400);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal string ReadManifestResourceString(Kernel kernel)
        {
            return ReadManifestResourceString(kernel, Assembly, ResourceName, Encoding);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        internal static string ReadManifestResourceString(Kernel kernel, Assembly assembly, string resourceName, Encoding encoding)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(assembly);
            Debug.AssertIsNotNull(resourceName);
            Debug.AssertIsNotNull(encoding);
#endif

            if (WebConfigurationSection.GetCurrent().DebugResource)
            {
                // 调试情况下，直接读取源文件内容
                string sourceFilePath = GetSourceFilePath(kernel, assembly, resourceName, NullLogger.Instance);
                if (!string.IsNullOrEmpty(sourceFilePath) && File.Exists(sourceFilePath))
                {
                    return File.ReadAllText(sourceFilePath, encoding);
                }
            }

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                return stream == null ? null : new StreamReader(stream, encoding).ReadToEnd();
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal byte[] InternalReadBytes(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif

            // 调试情况下，不使用缓存
            return WebConfigurationSection.GetCurrent().DebugResource
                ? new ResourceCache(runningContext, this, reader).Bytes
                : GetCache(runningContext).Bytes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal string InternalReadString(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            // 调试情况下，不使用缓存
            return WebConfigurationSection.GetCurrent().DebugResource
                ? new ResourceCache(runningContext, this, reader).String
                : GetCache(runningContext).String;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal string InternalGetHash(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            // 调试情况下，不使用缓存
            return WebConfigurationSection.GetCurrent().DebugResource
                ? new ResourceCache(runningContext, this, reader).Hash
                : GetCache(runningContext).Hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ResourceCache GetCache(IRunningContext runningContext)
        {
            string stamp = reader.GetStamp(runningContext, this);
            if (stamp != cacheStamp)
            {
                cache = null;
                cacheStamp = stamp;
            }
            return ConcurrentInitializer<ResourceCache>.EnsureInitialized(ref cache, () => new ResourceCache(runningContext, this, reader));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        internal static string InternalBuildKey(Assembly assembly, string resourceName)
        {
#if DEBUG
            Debug.AssertIsNotNull(assembly);
            Debug.AssertIsNotNull(resourceName);
#endif
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, $"{assembly.FullName}, {resourceName}");
        }

        #region 分析源文件路径

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        internal string GetSourceFilePath(Kernel kernel, ILogger logger)
        {
            return IsVirtual ? null : GetSourceFilePath(kernel, Assembly, ResourceName, logger);
        }

        /// <summary>
        /// 获取源文件路径，不支持时返回空引用（供调试方法使用）
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        private static string GetSourceFilePath(Kernel kernel, Assembly assembly, string resourceName, ILogger logger)
        {
            WebResourceProperty webResource;
            if (WebConfigurationSection.GetCurrent().Resources.TryGet(resourceName, out webResource))
            {
                return webResource.Path;
            }

            AssemblyDebugInfo assemblyDebugInfo = ProgramDatabaseParser.GetInstance(kernel).GetDebugInfo(assembly, logger);
            if (assemblyDebugInfo == null)
            {
                logger.ErrorFormat("Fail To Parse Assembly {0}.", assembly);
                return null;
            }

            if (!resourceName.StartsWith(assemblyDebugInfo.RootNamespace))
            {
                logger.ErrorFormat("Resource Name \"{0}\" Not Starts With \"{1}\".", resourceName, assemblyDebugInfo.RootNamespace);
                return null;
            }

            string sourceDirectory = assemblyDebugInfo.SourceDirectory;
            string sourceFileName = resourceName.Substring(assemblyDebugInfo.RootNamespace.Length + 1);

            do
            {
                string sourceFilePath = Path.Combine(sourceDirectory, sourceFileName);
                if (File.Exists(sourceFilePath))
                {
                    return sourceFilePath;
                }

                int firstCommaIndex = sourceFileName.IndexOf('.');
                if (firstCommaIndex < 0)
                {
                    return null;
                }
                sourceDirectory = Path.Combine(sourceDirectory, sourceFileName.Substring(0, firstCommaIndex));
                sourceFileName = sourceFileName.Substring(firstCommaIndex + 1);
            } while (!string.IsNullOrEmpty(sourceFileName));

            return null;
        }

        #endregion

        #region 缓存

        /// <summary>
        /// 缓存
        /// </summary>
        private sealed class ResourceCache
        {
            private readonly string _string;
            private readonly byte[] bytes;
            private readonly string hash;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="webResource"></param>
            /// <param name="reader"></param>
            public ResourceCache(IRunningContext runningContext, WebResource webResource, IResourceReader reader)
            {
                using (new PerformanceLog(Logger, nameof(ResourceCache)))
                {
                    IResourceTextReader textReader = reader as IResourceTextReader;
                    if (textReader != null)
                    {
                        _string = textReader.ReadString(runningContext, webResource);
                    }
                    bytes = reader.ReadBytes(runningContext, webResource);
                    hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, bytes);
                }
            }

            public string Hash
            {
                get { return hash; }
            }

            public byte[] Bytes
            {
                get { return bytes; }
            }

            public string @String
            {
                get { return _string; }
            }
        }

        #endregion

        #region 资源读取器

        /// <summary>
        /// 资源读取器
        /// </summary>
        private sealed class Reader: AbstractResourceTextReader
        {
            private string cacheString;
            private byte[] cacheBytes;
            private string cacheStamp;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="webResource"></param>
            /// <returns></returns>
            protected override byte[] ReadBytes(IRunningContext runningContext, WebResource webResource)
            {
                return cacheBytes ??= webResource.ReadManifestResourceBytes(runningContext.Kernel) ?? new byte[0];
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="webResource"></param>
            /// <returns></returns>
            protected override string ReadString(IRunningContext runningContext, WebResource webResource)
            {
                return cacheString ??= webResource.ReadManifestResourceString(runningContext.Kernel) ?? string.Empty;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="webResource"></param>
            /// <returns></returns>
            protected override string GetStamp(IRunningContext runningContext, WebResource webResource)
            {
                return cacheStamp ??= base.GetStamp(runningContext, webResource) ?? string.Empty;
            }
        }

        #endregion
    }
}
