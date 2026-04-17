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

using Ea.Authentication;
using Ea.Authorization;
using Ea.Expressive.SystemParameters;
using Ea.Extensive;
using Ea.Logging;
using Ea.Properties;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Ea
{
    /// <summary>
    /// 基本配置
    /// </summary>
    /// <remarks>
    /// 本类型的编写需要特别注意一点：
    /// 本类型以及成员类型中都不要调用Ea.Log（静态调用也不行），也不要调用任何含有Ea.Log的类型。
    /// 因为Ea.Log依赖本类型，如果本类型调用Ea.Log或调用了含有Log（静态调用）的其它类型，就导致静态初始化时的循环依赖错误。
    /// </remarks>
    public sealed class EaConfigurationSection: IConfigurationInitialization
    {
        /// <summary>
        /// 
        /// </summary>
        public const string RUN_DIRECTORY = "run";

        /// <summary>
        /// 
        /// </summary>
        public const string ADDINS_DIRECTORY = "addins";

        /// <summary>
        /// 
        /// </summary>
        public const string SECTION_NAME = "Ea";

        private string runDirectoryFullPath;
        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public EaConfigurationSection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="error"></param>
        internal EaConfigurationSection(string error)
        {
            RunDirectory = RUN_DIRECTORY;
            AddinSources = new List<AddinSourceProperty>();
            Log = new LogProperties();
            Publisher = new EaPublisherProperties();
            Authentication = new AuthenticationProperties();
            Error = error;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        public EaConfigurationSection(XmlNode section)
        {
            if (section.Attributes != null)
            {
                Beta = section.Attributes[nameof(Beta)] != null
                          && string.Equals(section.Attributes[nameof(Beta)].Value, Boolean.TrueString, StringComparison.InvariantCultureIgnoreCase);

                Debug = section.Attributes[nameof(Debug)] != null
                          && string.Equals(section.Attributes[nameof(Debug)].Value, Boolean.TrueString, StringComparison.InvariantCultureIgnoreCase);

                UnitTest = section.Attributes[nameof(UnitTest)] != null
                              && string.Equals(section.Attributes[nameof(UnitTest)].Value, Boolean.TrueString, StringComparison.InvariantCultureIgnoreCase);

                SkipMetaError = section.Attributes[nameof(SkipMetaError)] != null
                                      && string.Equals(section.Attributes[nameof(SkipMetaError)].Value, Boolean.TrueString, StringComparison.InvariantCultureIgnoreCase);

                // 是否可设计
                Designable = section.Attributes[nameof(Designable)] != null
                                  && string.Equals(section.Attributes[nameof(Designable)].Value, Boolean.TrueString, StringComparison.InvariantCultureIgnoreCase);
                // 备注
                Comment = section.Attributes[nameof(Comment)]?.Value;

            }

            RunDirectory = ReadRunDirectory(section);
            AddinSources = ReadAddinSources(section);
        }

        #region 载入

        /// <summary>
        /// 读取运行时目录
        /// </summary>
        /// <param name="section"></param>
        private static string ReadRunDirectory(XmlNode section)
        {
            string rd = XmlUtil.ReadAttrByPath(section, $"{nameof(RunDirectory)}/Value", null);
            return string.IsNullOrEmpty(rd) ? RUN_DIRECTORY : rd;
        }

        /// <summary>
        /// 读取插件来源
        /// </summary>
        /// <param name="section"></param>
        private static List<AddinSourceProperty> ReadAddinSources(XmlNode section)
        {
            List<AddinSourceProperty> list = new List<AddinSourceProperty>();
            XmlNodeList addinSources = section.SelectNodes($"{nameof(AddinSources)}/AddinSource");
            if (addinSources != null)
            {
                foreach (XmlNode childNode in addinSources)
                {
                    list.Add(new AddinSourceProperty(childNode));
                }
            }
            return list;
        }

        #endregion

        /// <summary>
        /// 运行目录
        /// </summary>
        [ConfigurationKeyName($"{nameof(RunDirectory)}:Value")]
        public string RunDirectory
        {
            get;
            set;
        } = RUN_DIRECTORY;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetRunDirectoryFullPath()
        {
            CheckInitializd();
            return runDirectoryFullPath;
        }

        /// <summary>
        /// 
        /// </summary>
        private void CheckInitializd()
        {
            if (!initialized)
            {
                throw new EaException(ExceptionLevel.Fatal, "请先调用配置的初始化！");
            }
        }

        /// <summary>
        /// 确保已初始化
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        public void EnsureInitialized(IConfigurationSection section)
        {
            if (initialized)
            {
                return;
            }

            DirectoryInfo startDir = new DirectoryInfo(Util.GetKernelAssemblyDirectory());
            runDirectoryFullPath = Path.Combine(startDir.FullName, string.IsNullOrEmpty(RunDirectory) ? RUN_DIRECTORY: RunDirectory);
            if (!Directory.Exists(runDirectoryFullPath))
            {
                Directory.CreateDirectory(runDirectoryFullPath);
            }

            // 子属性

            // 日志
            Log.Initialize(runDirectoryFullPath);

            // 插件来源
            if (AddinSources != null)
            {
                AddinSourceProperty[] addinSourceProperties = section.GetSection("AddinSources:AddinSource").Get<AddinSourceProperty[]>();
                if (addinSourceProperties != null)
                {
                    // 修正默认绑定只能绑一个的错误
                    if (addinSourceProperties.Length > AddinSources.Count)
                    {
                        AddinSources.Clear();
                        AddinSources.AddRange(addinSourceProperties);
                    }
                }

                // 初始化
                foreach (AddinSourceProperty addinSource in AddinSources)
                {
                    addinSource.Initialize(runDirectoryFullPath);
                }
            }
            else
            {
                AddinSources = new List<AddinSourceProperty>();
            }

            if (Authentication != null)
            {
                Authentication.DiagnosisAccesses.AddRange(section.GetSection("Authentication:DiagnosisAccesses:DiagnosisAccess").Get<DiagnosisAccess[]>());
            }
            else
            {
                Authentication = new AuthenticationProperties();
            }

            initialized = true;
        }

        /// <summary>
        /// 插件属性集合
        /// </summary>
        public List<AddinSourceProperty> AddinSources
        {
            get;
            set;
        }

        /// <summary>
        /// 采用开发版
        /// </summary>
        public bool Beta
        {
            get;
            set;
        }

        /// <summary>
        /// 打开调试状态
        /// </summary>
        public bool Debug
        {
            get;
            set;
        }

        /// <summary>
        /// 跳过（忽略）元模型错误，默认为开启。
        /// </summary>
        public bool SkipMetaError
        {
            get;
            set;
        }

        /// <summary>
        /// 是否处于单元测试之下（便于在单元测试下进行一些特殊的判断处理）
        /// </summary>
        public bool UnitTest
        {
            get;
            set;
        }

        /// <summary>
        /// 可设计
        /// </summary>
        public bool Designable
        {
            get;
            set;
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public LogProperties Log
        {
            get;
            set;
        } = new LogProperties();

        /// <summary>
        /// 发行商属性
        /// </summary>
        public EaPublisherProperties Publisher
        {
            get;
            set;
        } = new EaPublisherProperties();

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(nameof(Authentication))]
        public AuthenticationProperties Authentication
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static EaConfigurationSection GetCurrent()
        {
            return ConfigurationAccessor.GetSection<EaConfigurationSection>(SECTION_NAME);
        }
    }
}