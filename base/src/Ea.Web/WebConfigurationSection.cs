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
using Ea.Web.Authentication;
using Ea.Web.Css;
using Ea.Web.Resource;
using Ea.Web.Script;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebConfigurationSection: IConfigurationInitialization
    {
        /// <summary>
        /// 
        /// </summary>
        private const string SECTIOIN_NAME = "Ea.Web";

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly WebResourcePropertyCollection resources = new WebResourcePropertyCollection();
        private bool initialized;

        private List<FileSystemWatcher> watchers;

        /// <summary>
        /// 
        /// </summary>
        public WebConfigurationSection()
        {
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
        /// 侦听资源文件，没有则不侦听
        /// </summary>
        internal void ListenResources()
        {
            if (!DebugResource || Resources.Count == 0)
            {
                return;
            }

            Dictionary<string, HashSet<string>> directories = new Dictionary<string, HashSet<string>>();
            foreach(WebResourceProperty resource in Resources)
            {
                string directoryPath = Path.GetDirectoryName(resource.Path);
                CUtil.EnsureHashSet(directories, directoryPath).Add("*" + Path.GetExtension(resource.Path));
            }

            watchers = new List<FileSystemWatcher>();
            foreach (var dir in directories)
            {
                try
                {
                    FileSystemWatcher watcher = new FileSystemWatcher(dir.Key);
                    watcher.NotifyFilter = NotifyFilters.LastWrite;
                    watcher.Filter = "*";
                    watcher.Changed += OnChanged;
                    watcher.IncludeSubdirectories = false;
                    watcher.EnableRaisingEvents = true;
                    watchers.Add(watcher);
                }
                catch(Exception ex)
                {
                    Logger.Warn($"Fail to watch directory \"{dir.Key}\".", ex);
                }
                Logger.DebugFormat("Watch directory \"{0}\".", dir.Key);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            if (e.ChangeType != WatcherChangeTypes.Changed)
            {
                return;
            }

            Logger.InfoFormat("File \"{0}\" changed.", e.FullPath);
            using (IRunningContext runningContext = Kernel.CreateRunningContext($"{nameof(WebConfigurationSection)} {nameof(OnChanged)}"))
            {
                WebResourceManager.ReleaseInstance(runningContext.Kernel);
                ScriptResourceManager.ReleaseInstance(runningContext);
                CssResourceManager.ReleaseInstance(runningContext);
            }
        }

        /// <summary>
        /// 调试资源文件（包括样式文件、脚本文件）
        /// </summary>
        public bool DebugResource
        {
            get;
            set;
        }

        /// <summary>
        /// 把页面引入的合并样式、脚本写入 wwwroot 下的静态文件（文件名含内容 Hash，同时写出预压缩文件），
        /// 之后页面直接引用静态文件，避免每个请求都重新合并内容。
        /// <para>
        /// 仅在非调试模式（<see cref="DebugResource"/> 为 false）下生效；默认开启，写盘失败时自动回退到动态请求。
        /// </para>
        /// </summary>
        public bool StaticResource
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [Obsolete]
        public WebResourcePropertyCollection Resources
        {
            get { return resources; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        void IConfigurationInitialization.EnsureInitialized(IConfigurationSection section)
        {
            if (initialized)
            {
                return;
            }

            WebResourceProperty[] webResourceProperties = section.GetSection($"{nameof(Resources)}:Resource").Get<WebResourceProperty[]>();
            if (webResourceProperties != null && webResourceProperties.Length > 0)
            {
                resources.AddRange(webResourceProperties);
            }

            ListenResources();

            initialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public static WebConfigurationSection GetCurrent()
        {
            return ConfigurationAccessor.GetSection<WebConfigurationSection>(SECTIOIN_NAME);
        }
    }
}