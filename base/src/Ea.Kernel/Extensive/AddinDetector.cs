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
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Policy;
using System.Text;
using Ea.Data.Graphic;
using Ea.Properties;

namespace Ea.Extensive
{
    /// <summary>
    /// 插件探测器
    /// </summary>
    internal sealed class AddinDetector
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private const string KEY_OF_BASE_DIRECTORY = "BASE_DIRECTORY";
        private const string KEY_OF_DIRECTORY_PROPERTIES = "DIRECTORY_PROPERTIES";
        private const string KEY_OF_ADDINS = "ADDINS";
        // 插件加载配置
        private const string KEY_OF_ADDIN_LOADING = "ADDIN_LOADING";
        // 是否包含设计插件
        private const string KEY_OF_INCLUDE_DESIGNING = "INCLUDE_DESIGNING";
        // 是否包含调试插件
        private const string KEY_OF_INCLUDE_DEBUG = "INCLUDE_DEBUG";

        private readonly string baseDirectory;
        private readonly AddinSourceProperty[] directoryProperties;
        private readonly AddinLoading addinLoading;
        private readonly bool includeDesigning;
        private readonly bool includeDebug;

        /// <summary>
        /// 插件查找器
        /// </summary>
        /// <param name="baseDirectory"></param>
        /// <param name="directoryProperties"></param>
        public AddinDetector(string baseDirectory, IEnumerable<AddinSourceProperty> directoryProperties)
            : this(baseDirectory, directoryProperties, new AddinLoading(true), true, true)
        {
        }

        /// <summary>
        /// 插件查找器
        /// </summary>
        /// <param name="baseDirectory">基本目录，该目录下的插件都要载入</param>
        /// <param name="directoryProperties"></param>
        /// <param name="addinLoading">指定载入插件清单</param>
        /// <param name="includeDesigning">包括设计插件</param>
        /// <param name="includeDebug"></param>
        public AddinDetector(string baseDirectory, IEnumerable<AddinSourceProperty> directoryProperties, AddinLoading addinLoading, bool includeDesigning, bool includeDebug)
        {
#if DEBUG
            Debug.AssertIsNotNull(baseDirectory);
            Debug.AssertIsNotNull(addinLoading);
#endif

            this.baseDirectory = baseDirectory;
            this.directoryProperties = directoryProperties == null ? new AddinSourceProperty[0] : new List<AddinSourceProperty>(directoryProperties).ToArray();
            this.addinLoading = addinLoading;
            this.includeDesigning = includeDesigning;
            this.includeDebug = includeDebug;
        }

        /// <summary>
        /// 侦测目录下的所有插件
        /// </summary>
        /// <returns>侦测到的所有插件（已排序）</returns>
        public Addin[] Detect()
        {
            AppDomain appDomain = AppDomain.CurrentDomain;

            appDomain.SetData(KEY_OF_BASE_DIRECTORY, baseDirectory);
            appDomain.SetData(KEY_OF_DIRECTORY_PROPERTIES, directoryProperties);
            appDomain.SetData(KEY_OF_ADDIN_LOADING, addinLoading);
            appDomain.SetData(KEY_OF_INCLUDE_DESIGNING, includeDesigning);
            appDomain.SetData(KEY_OF_INCLUDE_DEBUG, includeDebug);
            appDomain.ReflectionOnlyAssemblyResolve += OnReflectionOnlyAssemblyResolve;
            Do();

            Addin[] results = (Addin[])appDomain.GetData(KEY_OF_ADDINS);
            return results;
        }

        #region 在新应用程序域中执行的方法

        /// <summary>
        /// 
        /// </summary>
        private static void Do()
        {
            /*
             * 本方法在新应用程序域中执行，逐一分析各个目录下的插件，
             * 位于基本目录的插件将被全部加载，而位于其它目录的插件则可以选择加载，因此应区别插件是否位于基本目录。
             */

            string baseDirectory = (string) AppDomain.CurrentDomain.GetData(KEY_OF_BASE_DIRECTORY);
            AddinSourceProperty[] addinDirectoryProperties = (AddinSourceProperty[]) AppDomain.CurrentDomain.GetData(KEY_OF_DIRECTORY_PROPERTIES);
            AddinLoading addinLoading = (AddinLoading) AppDomain.CurrentDomain.GetData(KEY_OF_ADDIN_LOADING);
            bool includeDesigning = (bool) AppDomain.CurrentDomain.GetData(KEY_OF_INCLUDE_DESIGNING);
            bool includeDebug = (bool)AppDomain.CurrentDomain.GetData(KEY_OF_INCLUDE_DEBUG);

            List<KeyValuePair<string, bool>> addinFileNames = new List<KeyValuePair<string, bool>>();
            AddAddinFiles(addinFileNames, Directory.GetFiles(baseDirectory, "*.dll", SearchOption.TopDirectoryOnly), true);
            AddAddinFiles(addinFileNames, Directory.GetFiles(baseDirectory, "*.exe", SearchOption.TopDirectoryOnly), true);
            foreach (AddinSourceProperty directoryProperty in addinDirectoryProperties)
            {
                if (!Directory.Exists(directoryProperty.GetDirectoryFullPath()))
                {
                    continue;
                }

                AddAddinFiles(addinFileNames, Directory.GetFiles(directoryProperty.GetDirectoryFullPath(), "*.dll", SearchOption.TopDirectoryOnly), false);
                AddAddinFiles(addinFileNames, Directory.GetFiles(directoryProperty.GetDirectoryFullPath(), "*.exe", SearchOption.TopDirectoryOnly), false);
            }

            Dictionary<Comb, Addin> addins = new Dictionary<Comb, Addin>();
            List<Addin> designingAddins = new List<Addin>();
            AddinAssemblyLoadContext assemblyLoadContext = new AddinAssemblyLoadContext();
            foreach (KeyValuePair<string, bool> addinFile in addinFileNames)
            {
                try
                {
                    Addin addin = ParseLibrary(assemblyLoadContext, addinFile.Key, addinFile.Value);

                    if (addin == null)
                    {
                        continue;
                    }

                    // 特殊处理设计插件
                    if ((addin.AddinTypes & AddinTypes.Design) > 0 && addin.DesignFor != Comb.Empty)
                    {
                        designingAddins.Add(addin);
                        continue;
                    }

                    if (addin.IsDefault || addinLoading.Contains(addin) || (includeDebug && (addin.AddinTypes & AddinTypes.Debug) > 0))
                    {
                        addins.Add(addin.Id, addin);
                    }
                }
                catch (BadImageFormatException)
                {
                    // 忽略对于非.NET程序集的加载错误
                    Logger.Info($"Ignore addin \"{addinFile.Key}\".");
                }
                catch (Exception ex)
                {
                    // 记录其它加载错误
                    if (addinFile.Key.StartsWith("Ea.", StringComparison.InvariantCultureIgnoreCase))
                    {
                        Logger.Error($"Detect addin \"{addinFile.Key}\" error.", ex);
                    }
                    else
                    {
                        // 忽略对于非Ea.程序集的加载错误
                        Logger.Info($"Ignore addin \"{addinFile.Key}\".", ex);
                    }
                }
            }

            if (includeDesigning)
            {
                foreach (Addin designingAddin in designingAddins)
                {
                    if (addins.ContainsKey(designingAddin.DesignFor))
                    {
                        addins.Add(designingAddin.Id, designingAddin);
                    }
                }
            }

            assemblyLoadContext.Unload();
            List<Addin> sortedAddins = Sort(addins.Values);

            AppDomain.CurrentDomain.SetData(KEY_OF_ADDINS, sortedAddins.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinFiles"></param>
        /// <param name="fileNames"></param>
        /// <param name="inBaseDirectory"></param>
        private static void AddAddinFiles(List<KeyValuePair<string, bool>> addinFiles, IEnumerable<string> fileNames, bool inBaseDirectory)
        {
            foreach (string fileName in fileNames)
            {
                if (fileName.EndsWith("Ea.Web.exe", StringComparison.InvariantCultureIgnoreCase))
                {
                    continue;
                }
                addinFiles.Add(new KeyValuePair<string, bool>(new FileInfo(fileName).FullName, inBaseDirectory));
            }
        }

        /// <summary>
        /// 载入依赖程序集
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        private static Assembly OnReflectionOnlyAssemblyResolve(object sender, ResolveEventArgs args)
        {
            string baseDirectory = (string) AppDomain.CurrentDomain.GetData(KEY_OF_BASE_DIRECTORY);
            AssemblyName name = new AssemblyName(args.Name);

            String baseAddinPath = Path.Combine(baseDirectory, name.Name + ".dll");
            if (File.Exists(baseAddinPath))
            {
                // 优先从基本目录中加载
                return Assembly.ReflectionOnlyLoadFrom(baseAddinPath);
            }

            AddinSourceProperty[] addinSourceProperties = (AddinSourceProperty[]) AppDomain.CurrentDomain.GetData(KEY_OF_DIRECTORY_PROPERTIES);
            foreach (AddinSourceProperty addinSourceProperty in addinSourceProperties)
            {
                string addinPath = Path.Combine(addinSourceProperty.GetDirectoryFullPath(), name.Name + ".dll");
                if (File.Exists(addinPath))
                {
                    // 其次从插件目录中加载
                    return Assembly.ReflectionOnlyLoadFrom(addinPath);
                }
            }

            return Assembly.ReflectionOnlyLoad(args.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assemblyLoadContext"></param>
        /// <param name="fileName"></param>
        /// <param name="inBaseDirectory"></param>
        private static Addin ParseLibrary(AssemblyLoadContext assemblyLoadContext, string fileName, bool inBaseDirectory)
        {
            Assembly assembly = assemblyLoadContext.LoadFromAssemblyPath(fileName);
            string attributeFullName = typeof (AddinAttribute).FullName;
            AssemblyName assemlbyName = assembly.GetName();

            foreach (CustomAttributeData attribute in CustomAttributeData.GetCustomAttributes(assembly))
            {
                if (attribute.Constructor.DeclaringType != null && attribute.Constructor.DeclaringType.FullName != attributeFullName)
                {
                    continue;
                }

                Comb id = Plain.DeserializeComb((string) attribute.ConstructorArguments[0].Value);
                string loadingEntry = InternalUtil.Serialize((Type) attribute.ConstructorArguments[1].Value);

                AddinTypes addinTypes = (AddinTypes) attribute.ConstructorArguments[2].Value;

                // 获取依赖插件标识列表
                ICollection<Comb> dependents = new List<Comb>();
                if (attribute.ConstructorArguments[3].Value != null)
                {
                    foreach (CustomAttributeTypedArgument arg in (ReadOnlyCollection<CustomAttributeTypedArgument>) attribute.ConstructorArguments[3].Value)
                    {
                        dependents.Add(Plain.DeserializeComb((string) arg.Value));
                    }
                }

                // 获取第三方插件名称列表
                ICollection<string> thirdParties = new List<string>();
                if (attribute.ConstructorArguments[4].Value != null)
                {
                    foreach (CustomAttributeTypedArgument arg in (ReadOnlyCollection<CustomAttributeTypedArgument>) attribute.ConstructorArguments[4].Value)
                    {
                        thirdParties.Add((string) arg.Value);
                    }
                }

                string title = null;
                Comb designFor = Comb.Empty;
                foreach(CustomAttributeNamedArgument customAttributeNamedArgument in attribute.NamedArguments)
                {
                    switch (customAttributeNamedArgument.MemberInfo.Name)
                    {
                        case nameof(AddinAttribute.DesignFor):
                            designFor = Plain.DeserializeComb((string)customAttributeNamedArgument.TypedValue.Value);
                            break;

                        case nameof(AddinAttribute.Title):
                            title = (string)customAttributeNamedArgument.TypedValue.Value;
                            break;
                    }
                }

                Addin addin = new Addin(fileName, id, assemlbyName, loadingEntry, addinTypes, inBaseDirectory, designFor, dependents, thirdParties, title);
                return addin;
            }
            return null;
        }

        /// <summary>
        /// 根据依赖关系对插件进行排序
        /// </summary>
        /// <param name="addins"></param>
        /// <returns></returns>
        private static List<Addin> Sort(ICollection<Addin> addins)
        {
            Graph<Comb> graph = new Graph<Comb>();
            foreach (Addin addin in addins)
            {
                if (graph.Nodes.Contains(addin.Id))
                {
                    Addin existed = (Addin) graph.Nodes[addin.Id].Data;
                    throw new AddinLoadException(Formatter.String(Resources.Ex_Ea_Extensive_AddinDetector_NodeIsExisted, addin.Id, addin.FileName, existed.FileName));
                }
                graph.Nodes.Add(new Node<Comb>(addin.Id, addin));
            }

            foreach (Addin addin in addins)
            {
                foreach (Comb dependent in addin.Dependents)
                {
                    if (!graph.Nodes.Contains(dependent))
                    {
                        throw new AddinLoadException(Formatter.String(Resources.Ex_Ea_Extensive_AddinDetector_NotFoundDependent, addin.FileName, dependent));
                    }
                    graph.Arcs.Add(new Arc<Comb>(addin.Id, dependent));
                }
            }

            List<Addin> results = new List<Addin>();
            List<Node<Comb>> nodes;
            while ((nodes = graph.PopNonefferents()).Count > 0)
            {
                foreach(Node<Comb> node in nodes)
                {
                    results.Add((Addin)node.Data);
                }
            }

            if (graph.Nodes.Count > 0)
            {
                StringBuilder builder = new StringBuilder();
                foreach (Node<Comb> n in graph.Nodes)
                {
                    builder.AppendLine(((Addin) n.Data).FileName);
                }
                throw new AddinLoadException(String.Format("以下插件存在循环依赖关系：\r\n{0}。", builder));
            }

            return results;
        }

        #endregion
    }
}