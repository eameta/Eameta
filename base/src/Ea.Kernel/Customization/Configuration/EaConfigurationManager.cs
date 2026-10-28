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
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Ea.Concurrent;
using Config = System.Configuration.Configuration;

namespace Ea.Customization.Configuration
{
    /// <summary>
    /// 应用级管理器
    /// </summary>
    /// <remarks>
    /// 自动合并系统配置和应用配置，在Kernel级别上进行缓冲。
    /// </remarks>
    public sealed class EaConfigurationManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string CONFIGURATION_PATH = "__EA_CONFIGURATION__";

        const string NODE_CONFIGURATION = "configuration";
        const string NODE_CONFIG_SECTIONS = "configSections";

        private readonly string filePath;
        private Config configuration;
        private readonly XmlDocument document;
        private readonly XmlElement documentElement;

        private readonly CowDictionary<string, EaConfigurationSection> cache = new CowDictionary<string, EaConfigurationSection>();

        /// <summary>
        /// 应用级配置管理器
        /// </summary>
        /// <param name="kernelProperties"></param>
        internal EaConfigurationManager(KernelProperties kernelProperties)
        {
            filePath = Path.Combine(kernelProperties.EraConfigDirectory, "Ea.config");

            document = new XmlDocument();
            // 互斥方式读取文件，避免冲突
            FileUtil.Mutex(filePath, () =>
            {
                // 文件不存在时，使用默认文件
                if (!File.Exists(filePath))
                {
                    string defaultXml = ReadDefaultConfigFile();
                    File.WriteAllText(filePath, defaultXml);
                    Logger.Info($"Save xml file: {filePath}.");
                }

                try
                {
                    document.Load(filePath);
                }
                catch (XmlException ex)
                {
                    Logger.Error($"Fail to load xml file: {filePath}.", ex);
                    document.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<configuration></configuration>");
                }
            });

            documentElement = document.DocumentElement;
            if (documentElement == null)
            {
                documentElement = document.CreateElement(NODE_CONFIGURATION);
                document.AppendChild(documentElement);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string ReadDefaultConfigFile()
        {
            const string RES_NAEM = "Ea.Customization.Configuration.Ea.config";
            using (Stream stream = GetType().Assembly.GetManifestResourceStream(RES_NAEM))
            {
                if (stream == null)
                {
                    throw new ConfigurationException($"Not Found {RES_NAEM}.");
                }

                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// 配置文件路径
        /// </summary>
        public string FilePath
        {
            get { return filePath; }
        }

        /// <summary>
        /// 
        /// </summary>
        private Config Configuration
        {
            get { return ConcurrentInitializer<Config>.EnsureInitialized(ref configuration, CreateConfiguration); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Config CreateConfiguration()
        {
            ExeConfigurationFileMap fileMap = new ExeConfigurationFileMap();
            fileMap.ExeConfigFilename = filePath;
            return ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
        }

        /// <summary>
        /// 获取指定名称的配置节
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sectionName"></param>
        /// <returns></returns>
        public T GetSection<T>(string sectionName) where T : EaConfigurationSection
        {
            ArgumentValidation.CheckEmpty(nameof(sectionName), sectionName);
            return (T)GetSection(sectionName, typeof(T));
        }

        /// <summary>
        /// 获取指定名称的配置节
        /// </summary>
        /// <param name="sectionName"></param>
        /// <param name="sectionType"></param>
        /// <returns></returns>
        public EaConfigurationSection GetSection(string sectionName, Type sectionType)
        {
            ArgumentValidation.CheckEmpty(nameof(sectionName), sectionName);
            ArgumentValidation.CheckNull(nameof(sectionType), sectionType);
            return cache.GetOrAdd(sectionName, delegate { return (EaConfigurationSection)CreateSection(sectionName, sectionType); });
        }

        /// <summary>
        /// 创建指定名称的配置节
        /// </summary>
        /// <param name="sectionName"></param>
        /// <param name="sectionType"></param>
        /// <returns></returns>
        private ConfigurationSection CreateSection(string sectionName, Type sectionType)
        {
            ConfigurationSection section = null;
            try
            {
                section = Configuration.GetSection(sectionName);
            }
            catch(ConfigurationErrorsException ex)
            {
                // 收集完整诊断信息
                var errorDetail = new StringBuilder();
                errorDetail.AppendLine($"配置节: {sectionName}");
                errorDetail.AppendLine($"配置文件路径: {FilePath}");

                // 异常自身的基本信息
                errorDetail.AppendLine($"异常消息: {ex.Message}");
                errorDetail.AppendLine($"BareMessage: {ex.BareMessage}");  // 不含文件名行号的纯消息
                if (!string.IsNullOrEmpty(ex.Filename))
                {
                    errorDetail.AppendLine($"文件名: {ex.Filename}");
                }
                if (ex.Line > 0)
                {
                    errorDetail.AppendLine($"错误行号: {ex.Line}");
                }

                // 内部异常
                if (ex.InnerException != null)
                {
                    errorDetail.AppendLine($"内部异常: {ex.InnerException.GetType().FullName} - {ex.InnerException.Message}");
                    errorDetail.AppendLine($"内部异常堆栈: {ex.InnerException.StackTrace}");
                }

                // 如果配置文件格式异常，就可能导致这样的错误。
                Logger.Error($"加载配置节失败：\n{errorDetail}", ex);
            }
            return section ?? ((ConfigurationSection)Activator.CreateInstance(sectionType, true));
        }

        /// <summary>
        /// 确保指定的应用配置节点已生成
        /// </summary>
        /// <param name="entryPoint"></param>
        /// <param name="sectionName"></param>
        /// <param name="nodeNames"></param>
        /// <returns></returns>
        public XmlNode EnsureNode(Type entryPoint, string sectionName, params string[] nodeNames)
        {
            XmlNode sectionNode = EnsureSectionNode(document, entryPoint, sectionName);
            return nodeNames.Length == 0 ? sectionNode : EnsureNode(sectionNode, nodeNames);
        }

        /// <summary>
        /// 确保节点生成
        /// </summary>
        /// <param name="sectionNode"></param>
        /// <param name="nodeNames"></param>
        /// <returns></returns>
        private static XmlNode EnsureNode(XmlNode sectionNode, IEnumerable<string> nodeNames)
        {
            XmlNode parentNode = sectionNode;
            foreach (string nodeName in nodeNames)
            {
                XmlNode node = parentNode.SelectSingleNode(nodeName);
                if (node == null)
                {
                    node = sectionNode.OwnerDocument.CreateElement(nodeName);
                    parentNode.AppendChild(node);
                }
                parentNode = node;
            }
            return parentNode;
        }

        /// <summary>
        /// 确保配置节生成
        /// </summary>
        /// <param name="document"></param>
        /// <param name="entryPoint"></param>
        /// <param name="sectionName"></param>
        /// <returns></returns>
        private static XmlNode EnsureSectionNode(XmlDocument document, Type entryPoint, string sectionName)
        {
            XmlElement documentElement = document.DocumentElement;
            if (documentElement == null)
            {
                documentElement = document.CreateElement(NODE_CONFIGURATION);
                document.AppendChild(documentElement);
            }

            XmlNode sectionNode = documentElement.SelectSingleNode(sectionName);
            if (sectionNode == null)
            {
                // 确保配置节头部声明的父节点生成
                XmlNode configSections = documentElement.SelectSingleNode(NODE_CONFIG_SECTIONS);
                if (configSections == null)
                {
                    configSections = document.CreateElement(NODE_CONFIG_SECTIONS);
                    documentElement.AppendChild(configSections);
                }

                // 确保配置节头部声明节点生成
                XmlNode headNode = documentElement.SelectSingleNode($"section[name='{sectionName}']");
                if (headNode == null)
                {
                    headNode = document.CreateElement("section");
                    XmlUtil.AddAttribute(headNode, "name", sectionName);
                    XmlUtil.AddAttribute(headNode, "type", Plain.Serialize(entryPoint));
                    configSections.AppendChild(headNode);
                }

                // 确保配置节生成
                sectionNode = document.CreateElement(sectionName);
                documentElement.AppendChild(sectionNode);
            }
            return sectionNode;
        }

        /// <summary>
        /// 获取指定配置节中的指定节点，找不到时返回空引用
        /// </summary>
        /// <param name="sectionName"></param>
        /// <param name="nodeNames"></param>
        /// <returns></returns>
        public XmlNode GetNode(string sectionName, params string[] nodeNames)
        {
            ArgumentValidation.CheckEmpty(sectionName, nameof(sectionName));

            XmlNode sectionNode = documentElement.SelectSingleNode(sectionName);
            if (sectionNode == null)
            {
                return null;
            }

            return nodeNames.Length == 0 ? sectionNode : sectionNode.SelectSingleNode(String.Join("/", nodeNames));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Save(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            // 互斥方式写入配置，避免冲突
            FileUtil.Mutex(filePath, delegate { document.Save(filePath); });

            // 保存到配置数据中
            EaConfigurationCustom eaConfigurationCustom = new EaConfigurationCustom();
            eaConfigurationCustom.Value = FileUtil.MutexReadString(filePath, Encoding.UTF8);
            runningContext.Execute(runningContext.Service<ICustomService>().CreateSetCommand(eaConfigurationCustom));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sectionName"></param>
        public void Refresh(string sectionName)
        {
            ArgumentValidation.CheckNull(nameof(sectionName), sectionName);
            configuration = null;
            cache.TryRemove(sectionName, out _);
        }

        /// <summary>
        /// 对比数据库中的配置文件内容与硬盘上的配置文件内容，如果不一致，则用数据库中的文件替换掉硬盘
        /// </summary>
        /// <param name="runningContext"></param>
        public bool Compare(IRunningContext runningContext)
        {
            EaConfigurationCustom eaConfigurationCustom;
            if (CustomUtil.TryGet(runningContext, out eaConfigurationCustom))
            {
                // 对比文件内容并替换
                return FileUtil.MutexCompareAndWrite(filePath, eaConfigurationCustom.Value);
            }
            return false;
        }
    }
}