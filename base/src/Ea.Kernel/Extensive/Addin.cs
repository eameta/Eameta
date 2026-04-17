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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [DebuggerDisplay("{LoadingEntry} - {FileName}")]
    public sealed class Addin
    {
        private readonly Comb id;
        private readonly string fileName;
        private readonly AssemblyName assemblyName;
        private readonly string loadingEntry;
        private readonly AddinTypes addinTypes;
        private readonly bool isDefault;
        private readonly Comb designFor;
        private readonly ICollection<Comb> dependents;
        private readonly ICollection<string> thirdParties;
        private readonly string title;

        [NonSerialized] private Assembly assembly;
        [NonSerialized] private Version version;
        [NonSerialized] private TimeSpan timeConsuming;

        private volatile Dictionary<Comb, Type> cachedTypes;

        /// <summary>
        /// 插件
        /// </summary>
        /// <param name="fileName">文件名（含路径）</param>
        /// <param name="id"></param>
        /// <param name="assemblyName"></param>
        /// <param name="loadingEntry"></param>
        /// <param name="addinTypes"></param>
        /// <param name="isDefault"></param>
        /// <param name="designFor"></param>
        /// <param name="dependents"></param>
        /// <param name="thirdParties"></param>
        /// <param name="title"></param>
        public Addin(string fileName, Comb id, AssemblyName assemblyName, string loadingEntry, AddinTypes addinTypes, bool isDefault, Comb designFor, IEnumerable<Comb> dependents, IEnumerable<string> thirdParties, string title)
        {
            this.fileName = fileName;
            this.id = id;
            this.assemblyName = assemblyName;
            this.loadingEntry = loadingEntry;
            this.addinTypes = addinTypes;
            this.isDefault = isDefault;
            this.designFor = designFor;

            this.dependents = dependents == null
                                        ? (ICollection<Comb>)CUtil.EmptyCombs
                                        : CUtil.Unique(dependents).AsReadOnly();

            this.thirdParties = thirdParties == null
                                          ? (ICollection<string>)CUtil.EmptyStrings
                                          : CUtil.Unique(thirdParties).AsReadOnly();

            this.title = title;
        }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 文件全面（含路径）
        /// </summary>
        public string FileName
        {
            get { return fileName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Version Version
        {
            get { return version; }
        }

        /// <summary>
        /// 程序集完整标识
        /// </summary>
        public AssemblyName AssemblyName
        {
            get { return assemblyName; }
        }

        /// <summary>
        /// 载入点
        /// </summary>
        public string LoadingEntry
        {
            get { return loadingEntry; }
        }

        /// <summary>
        /// 插件类型
        /// </summary>
        public AddinTypes AddinTypes
        {
            get { return addinTypes; }
        }

        /// <summary>
        /// 是否缺省插件（位于Web程序的bin目录或WinForm程序的当前目录下的都是缺省加载的插件）
        /// </summary>
        public bool IsDefault
        {
            get { return isDefault; }
        }

        /// <summary>
        /// 设计目标插件标识（即当前插件是指定标识插件的配套设计插件）
        /// </summary>
        public Comb DesignFor
        {
            get { return designFor; }
        }

        /// <summary>
        /// 依赖插件标识集合
        /// </summary>
        internal ICollection<Comb> Dependents
        {
            get { return dependents; }
        }

        /// <summary>
        /// 第三方依赖组件
        /// </summary>
        internal ICollection<string> ThirdParties
        {
            get { return thirdParties; }
        }

        /// <summary>
        /// 友好标题
        /// </summary>
        public string Title
        {
            get { return title ?? AssemblyName.Name; }
        }

        /// <summary>
        /// 异常消息（为空表示没有异常）
        /// </summary>
        public string ExceptionMessage
        {
            get;
            set;
        }

        /// <summary>
        /// 加载耗时
        /// </summary>
        public TimeSpan TimeConsuming
        {
            get { return timeConsuming; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Assembly Assembly
        {
            get { return assembly; }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="logger"></param>
        internal void Initialize(ILogger logger)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            if (String.IsNullOrEmpty(loadingEntry))
            {
                throw new AddinLoadException(String.Format("无法加载插件“{0}（{1}）”，该插件的载入点为空。", fileName, assemblyName));
            }

            Type loadingEntryType;
            try
            {
                loadingEntryType = Type.GetType(loadingEntry, true);
            }
            catch (Exception ex)
            {
                throw new AddinLoadException(String.Format("尝试使用插件“{0}（{1}）”的进入点“{2}”进行加载时发生错误。", fileName, assemblyName, loadingEntry), ex);
            }

            if (loadingEntryType == null)
            {
                throw new AddinLoadException(String.Format("无法加载插件“{0}（{1}）”，无法找到进入点“{2}”。", fileName, assemblyName, loadingEntry));
            }

            assembly = loadingEntryType.Assembly;
            version = Util.GetVersion(assembly);

            stopwatch.Stop();
            timeConsuming = stopwatch.Elapsed;
            if (logger.IsInfoEnabled)
            {
                logger.InfoFormat(@"Addin ""{0}"" Initialized, consume {1} ms:
    Assembly = ""{2}""
    FileName = ""{3}""
    Location = ""{4}"".",
                                AssemblyName.Name,
                                timeConsuming.TotalMilliseconds,
                                AssemblyName.FullName,
                                FileName,
                                assembly.Location);
            }
        }

        /// <summary>
        /// 获取类型
        /// </summary>
        /// <param name="fullName"></param>
        /// <param name="throwOnError"></param>
        /// <returns></returns>
        public Type GetType(string fullName, bool throwOnError)
        {
            return assembly.GetType(fullName, throwOnError);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool TryGetType(Comb typeId, out Type type)
        {
            return GetCachedTypes().TryGetValue(typeId, out type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Dictionary<Comb, Type> GetCachedTypes()
        {
            if (cachedTypes != null)
            {
                return cachedTypes;
            }

            Dictionary<Comb, Type> dict = new Dictionary<Comb, Type>();
            foreach(Type type in assembly.GetTypes())
            {
                Comb typeId;
                if (Util.TryGetTypeFixedId(type, out typeId))
                {
                    dict.Add(typeId, type);
                }
            }
            cachedTypes = dict;

            return cachedTypes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public List<Type> FindTypes(Expression expression)
        {
            ArgumentValidation.CheckEmpty(nameof(expression), expression);
            return new ExtensionFinder(this).Find(expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public T NullsafeCreateInstance<T>(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            List<Type> types = new ExtensionFinder(this).Find(ExtensionExpression.ConcreteClass(typeof(T)));
            if (types.Count == 0)
            {
                return default;
            }
            return (T)kernel.CreateInstance(types.First());
        }

        #region 工具类：侦测出所有可以配置插件（非必要、非设计、非调试）

        /// <summary>
        /// 侦测出所有可以配置插件（非必要、非设计、非调试）
        /// </summary>
        /// <param name="kernelProperties"></param>
        /// <returns></returns>
        public static List<Addin> DetectAllConfigurable(KernelProperties kernelProperties)
        {
            ArgumentValidation.CheckNull(nameof(kernelProperties), kernelProperties);
            AddinDetector detector = new AddinDetector(Util.GetKernelAssemblyDirectory(), kernelProperties.ConfigurationSection.AddinSources);
            List<Addin> addins = new List<Addin>();
            foreach(Addin addin in detector.Detect())
            {
                if (addin.IsDefault || (addin.AddinTypes & (AddinTypes.Design | AddinTypes.Debug)) > 0)
                {
                    continue;
                }
                addins.Add(addin);
            }
            return addins;
        }

        #endregion
    }
}