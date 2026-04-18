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

using System.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FileStoringConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        private const string SECTION_NAME = "Ea.FileStoring";

        /// <summary>
        /// 
        /// </summary>
        public const string DEFAULT_DIRECTORY = @"../files";

        /// <summary>
        /// 
        /// </summary>
        public FileStoringConfigurationSection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        public FileStoringConfigurationSection(XmlNode xmlNode)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            Directory = XmlUtil.ReadAttr(xmlNode, nameof(Directory), DEFAULT_DIRECTORY);
        }

        /// <summary>
        /// 存储目录
        /// </summary>
        public string Directory
        {
            get;
            set;
        } = DEFAULT_DIRECTORY;

        /// <summary>
        /// 
        /// </summary>
        public static FileStoringConfigurationSection GetCurrent()
        {
            return ConfigurationAccessor.GetSection<FileStoringConfigurationSection>(SECTION_NAME);
        }
    }
}