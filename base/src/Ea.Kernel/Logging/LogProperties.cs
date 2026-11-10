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

using Ea.Customization.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LogProperties
    {
        private const string DIRECTORY = "logs";
        private const string DEFAULT_FACTORY = "Ea.Logging.Log4Net.Log4NetFactory, Ea.Logging.Log4Net";

        private string directoryFullPath;
        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public string DirectoryPath
        {
            get;
            set;
        } = DIRECTORY;

        /// <summary>
        /// 
        /// </summary>
        public string Factory
        {
            get;
            set;
        } = DEFAULT_FACTORY;

        /// <summary>
        /// 性能日志的最小耗时（毫秒），小于等于0表示全量记录
        /// </summary>
        public int PerformanceMinDurationMs
        {
            get;
            set;
        }

        /// <summary>
        /// 每个跟踪最多记录的跨度数量，小于等于0表示不限制
        /// </summary>
        public int PerformanceMaxSpansPerTrace
        {
            get;
            set;
        } = 1000;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runDirectoryFullPath"></param>
        internal void Initialize(string runDirectoryFullPath)
        {
            if (initialized) return;

            directoryFullPath = Path.Combine(runDirectoryFullPath, string.IsNullOrEmpty(DirectoryPath)? DIRECTORY : DirectoryPath);
            if (!Directory.Exists(directoryFullPath))
            {
                Directory.CreateDirectory(directoryFullPath);
            }

            initialized = true;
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
        /// 获取完全路径
        /// </summary>
        /// <returns></returns>
        public string GetDirectoryFullPath()
        {
            CheckInitializd();
            return directoryFullPath;
        }
    }
}
