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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Properties;
using Ea.Security;
using Ea.Xml;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据存储项
    /// </summary>
    [GuidAttribute("b5d67403-6087-40fd-bd74-ba78b2bbc7f0")] //0374d6b58760fd40bd74ba78b2bbc7f0
    public sealed class MetaItem
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string PROPERTY_STORE_TYPE = "StoreType";

        /// <summary>
        /// 
        /// </summary>
        public static readonly HashType HashType = HashType.Sha1;

        /// <summary>
        /// 
        /// </summary>
        public static readonly BinaryFormatType BinaryFormatType = BinaryFormatType.ZBase32;

        private static readonly IList<int> EmptyCultures = new List<int>().AsReadOnly();

        private readonly MetaStoreType storeType;
        private readonly string path;
        private readonly Comb id;
        private readonly int lcid;
        private readonly IList<int> cultures;
        private readonly long version;
        private string hash;
        private int length;
        private string content;

        private MetaModelSource source;
        private MetaModelSource allSource;

        private string nameCache;
        private string versionFriendlyName;

        /// <summary>
        /// 元数据项
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="path"></param>
        public MetaItem(MetaStoreType storeType, string path)
            : this(storeType, path, Comb.Empty, 0, null, null, 0, 0)
        {
        }

        /// <summary>
        /// 元数据项
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="path"></param>
         /// <param name="id"></param>
       public MetaItem(MetaStoreType storeType, string path, Comb id)
            : this(storeType, path, id, 0, null, null, 0, 0)
        {
        }

        /// <summary>
        /// 元数据项
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="path"></param>
        /// <param name="lcid"></param>
        public MetaItem(MetaStoreType storeType, string path, int lcid)
            : this(storeType, path, Comb.Empty, lcid, null, null, 0, 0)
        {
        }

        /// <summary>
        /// 元数据项
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="path"></param>
        /// <param name="id"></param>
        /// <param name="lcid"></param>
        /// <param name="cultures"></param>
        /// <param name="hash"></param>
        /// <param name="length"></param>
        /// <param name="version"></param>
        public MetaItem(MetaStoreType storeType, string path, Comb id, int lcid, IEnumerable<int> cultures, string hash, int length, long version)
        {
            ArgumentValidation.CheckNull(nameof(path), path);
#if DEBUG
            Debug.Assert(storeType != MetaStoreType.None);
#endif
            if (path.Length > 500)
            {
                throw new MetaException(String.Format("Path \"{0}\"is too long.", path));
            }

            this.storeType = storeType;
            
            this.path = path;

            this.id = id;
            this.lcid = lcid;
            this.cultures = cultures == null ? EmptyCultures : new List<int>(cultures).AsReadOnly();
            this.hash = hash;
            this.length = length;
            this.version = version;
            allSource = MetaUtil.ToModelSource(storeType);
        }

        /// <summary>
        /// 元数据类型
        /// </summary>
        public MetaStoreType StoreType
        {
            get { return storeType; }
        }

        /// <summary>
        /// 对应的元模型来源
        /// </summary>
        public MetaModelSource Source
        {
            get
            {
                if (source == MetaModelSource.None)
                {
                    switch (storeType)
                    {
                        case MetaStoreType.Basic:
                            source = MetaModelSource.Basic;
                            break;

                        case MetaStoreType.Special:
                            source = MetaModelSource.Special;
                            break;

                        case MetaStoreType.Implement:
                            source = MetaModelSource.Implement;
                            break;

                        default:
                            throw new NotSupportedException(storeType.ToString());
                    }
                }
                return source;
            }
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
        /// 元数据存储项名称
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
                if (String.IsNullOrEmpty(content) && length > 0)
                {
                    // 采用了延迟加载，不允许直接读取内容
                    throw new MetaException(Formatter.String(Resources.Ex_Ea_Meta_MetaItem_ContentLazyLoading, path));
                }
                return content;
            }
            set { SetContent(value, true); }
        }

        /// <summary>
        /// 是否延迟加载
        /// </summary>
        public bool IsLazyLoading
        {
            get { return String.IsNullOrEmpty(content) && length > 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public MetaItem SetContent(string value)
        {
            return SetContent(value, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="calculateHash"></param>
        public MetaItem SetContent(string value, bool calculateHash)
        {
            ArgumentValidation.CheckNull("value", value);
            content = value;
            length = content == null ? 0 : content.Length;
            hash = content == null ? null : HashUtil.Compute(HashType, BinaryFormatType, content);
            return this;
        }

        /// <summary>
        /// 版本号
        /// </summary>
        public long Version
        {
            get { return version; }
        }

        /// <summary>
        /// 版本号友好名称
        /// </summary>
        public string VersionFriendlyName
        {
            get { return versionFriendlyName ??= BuildVersionFriendlyName(Version); }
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

        /// <summary>
        /// Hash值（根据内容自动计算）
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 全部来源
        /// </summary>
        public MetaModelSource AllSource
        {
            get { return allSource; }
        }

        /// <summary>
        /// 是否是资源项
        /// </summary>
        public bool IsResource
        {
            get { return Lcid != 0; }
        }

        /// <summary>
        /// 文化区域标识
        /// </summary>
        public int Lcid
        {
            get { return lcid; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<int> Cultures
        {
            get { return cultures; }
        }

        private MetaContentType contentType = MetaContentType.Xml;
        private MetaStagingOperation stagingOperation;
        private bool isStaging;
        private Comb transactionId;
        private long baseVersion;

        /// <summary>
        /// 内容类型（Xml、Json、Plain）
        /// </summary>
        public MetaContentType ContentType
        {
            get { return contentType; }
            set { contentType = value; }
        }

        /// <summary>
        /// 暂存操作类型（仅暂存内容有效）
        /// </summary>
        public MetaStagingOperation StagingOperation
        {
            get { return stagingOperation; }
            set { stagingOperation = value; }
        }

        /// <summary>
        /// 是否是暂存（修订中）内容
        /// </summary>
        public bool IsStaging
        {
            get { return isStaging; }
            set { isStaging = value; }
        }

        /// <summary>
        /// 所属变更事务标识（仅暂存内容有效）
        /// </summary>
        public Comb TransactionId
        {
            get { return transactionId; }
            set { transactionId = value; }
        }

        /// <summary>
        /// 暂存内容所基于的正式版本号（仅暂存内容有效）
        /// </summary>
        public long BaseVersion
        {
            get { return baseVersion; }
            set { baseVersion = value; }
        }

        /// <summary>
        /// 历史记录的数据ID
        /// </summary>
        public Comb HistoryId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void AddSource(MetaModelSource value)
        {
            allSource |= value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_lcid"></param>
        /// <returns></returns>
        public MetaItem CreateResource(int _lcid)
        {
            return new MetaItem(storeType, path, id, _lcid, null, null, 0, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public MetaItem Clone()
        {
            MetaItem clone = new MetaItem(storeType, path, id, lcid, cultures, hash, length, version);
            clone.content = content;
            clone.allSource = allSource;
            clone.contentType = contentType;
            clone.stagingOperation = stagingOperation;
            clone.isStaging = isStaging;
            clone.transactionId = transactionId;
            clone.baseVersion = baseVersion;
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="newPath"></param>
        /// <returns></returns>
        public MetaItem RenamePath(string newPath)
        {
            MetaItem clone = new MetaItem(storeType, newPath, id, lcid, cultures, hash, length, version);
            clone.content = content;
            clone.allSource = allSource;
            clone.contentType = contentType;
            clone.stagingOperation = stagingOperation;
            clone.isStaging = isStaging;
            clone.transactionId = transactionId;
            clone.baseVersion = baseVersion;
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public T Deserialize<T>(Kernel kernel) where T : IPrimaryMetaModel
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            // 跳过模型反序列化错误
            XmlDeserializationOptions options = new XmlDeserializationOptions();
            options.SkipError = kernel.SkipMetaError;

            XmlDeserializer xmlDeserializer = new XmlDeserializer(XmlClass.GetPool(kernel), options, null);
            T result = xmlDeserializer.Deserialize<T>(kernel, Content);
            result.SetMetaItem(this, xmlDeserializer.GetExceptions());

            if (xmlDeserializer.HasException && Logger.IsErrorEnabled)
            {
                foreach (Exception ex in xmlDeserializer.GetExceptions())
                {
                    Logger.Error(String.Format("Fail to deserialize MetaItem(path = {0}) to {1}.", Path, typeof (T)), ex);
                }
            }

            return result;
        }
    }
}