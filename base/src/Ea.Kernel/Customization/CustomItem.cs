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
using Ea.Security;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CustomItem
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly HashType HashType = HashType.Sha1;
        /// <summary>
        /// 
        /// </summary>
        public static readonly BinaryFormatType BinaryFormatType = BinaryFormatType.ZBase32;

        private readonly string path;
        private readonly Comb id;
        private string content;
        private string hash;
        private int length;
        private readonly long version;

        private string nameCache;
        private string versionFriendlyName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        public CustomItem(string path)
        {
            ArgumentValidation.CheckNull(nameof(path), path);
            this.path = path;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="id"></param>
        /// <param name="hash"></param>
        /// <param name="length"></param>
        /// <param name="version"></param>
        public CustomItem(string path, Comb id, string hash, int length, long version)
        {
            ArgumentValidation.CheckNull( nameof(path), path );

            this.path = path;
            this.id = id;
            this.hash = hash;
            this.length = length;
            this.version = version;
        }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path
        {
            get { return path; }
        }

        /// <summary>
        /// 唯一标识（主要用于记录实际存储元数据的数据标识）
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 元数据存储项名称（即最后一段路径）
        /// </summary>
        public string Name
        {
            get { return nameCache ??= path.Substring(path.LastIndexOf(MetaUtil.PATH_SEPARATOR_CHAR) + 1); }
        }

        /// <summary>
        /// 数据长度
        /// </summary>
        public int Length
        {
            get { return length; }
        }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content
        {
            get
            {
                return content;
            }
            set { SetContent(value, true); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public CustomItem SetContent(string value)
        {
            return SetContent(value, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="calculateHash"></param>
        public CustomItem SetContent(string value, bool calculateHash)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            content = value;
            length = content == null ? 0 : content.Length;
            hash = content == null ? null : HashUtil.Compute(HashType, BinaryFormatType, content);
            return this;
        }

        /// <summary>
        /// Hash值（根据内容自动计算）
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 版本
        /// </summary>
        public long Version
        {
            get => version;
        }

        /// <summary>
        /// 
        /// </summary>
        public string VersionFriendlyName
        {
            get => versionFriendlyName ??= BuildVersionFriendlyName(Version);
        }


        /// <summary>
        /// 组装版本号友好名称
        /// </summary>
        /// <param name="version"></param>
        /// <returns></returns>
        public static string BuildVersionFriendlyName(long version)
        {
            DateTime dateTime = new DateTime(version);
            dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
            return dateTime.ToString("yyyy.MMdd.HHmmss") + "." + (version - dateTime.Ticks);
        }
    }
}
