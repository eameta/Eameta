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
using System.Diagnostics;
using System.IO;
using System.Text.Json.Nodes;
using System.Xml;

namespace Ea.Extensive
{
    /// <summary>
    /// 插件源属性
    /// </summary>
    [Serializable]
    public sealed class AddinSourceProperty
    {
        private string directoryFullPath;
        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public AddinSourceProperty()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directory"></param>
        internal AddinSourceProperty(string directory)
        {
            Directory = directory;
        }

        /// <summary>
        /// 插件属性
        /// </summary>
        /// <param name="jsonRoot"></param>
        internal AddinSourceProperty(JsonObject jsonRoot)
        {
            Directory = jsonRoot[nameof(Directory)].GetValue<string>();
        }

        /// <summary>
        /// 插件目录
        /// </summary>
        public string Directory
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runDirectoryFullPath"></param>
        internal void Initialize(string runDirectoryFullPath)
        {
            if (initialized) return;

            directoryFullPath = Path.Combine(runDirectoryFullPath, Directory);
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