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

namespace Ea.Meta
{
    /// <summary>
    /// 元数据缓存节点（缓存节点可能只是目录，也可能是元数据项，但不包括内容）
    /// </summary>
    sealed partial class MetaCacheNode
    {
        private readonly Comb id;
        private readonly string path;
        private readonly int lcid;
        private readonly List<int> cultures;
        private string hash;
        private int length;
        private long version;

        private readonly bool isDirectory;

        private string nodeHash;
        private int childItemCount;

        /// <summary>
        /// 元数据缓存项（缓存节点可能只是目录，也可能是元数据项，但不包括内容）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="path"></param>
        /// <param name="lcid"></param>
        /// <param name="hash"></param>
        /// <param name="isDirectory"></param>
        /// <param name="length"></param>
        /// <param name="version"></param>
        public MetaCacheNode( Comb id, string path, int lcid, string hash, bool isDirectory, int length, long version)
        {
            this.id = id;
            this.path = path;
            this.lcid = lcid;
            this.hash = hash ?? String.Empty;
            this.length = length;
            this.isDirectory = isDirectory;
            this.version = version;
            cultures = new List<int>();
        }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Path
        {
            get { return path; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Lcid
        {
            get { return lcid; }
        }

        /// <summary>
        /// 
        /// </summary>
        public List<int> Cultures
        {
            get { return cultures; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
            internal set { hash = value; }
        }

        /// <summary>
        /// 节点Hash值，根据自身及下级节点计算的Hash值
        /// </summary>
        public string NodeHash
        {
            get { return nodeHash; }
            internal set { nodeHash = value; }
        }

        /// <summary>
        /// 直接子项数
        /// </summary>
        public int ChildItemCount
        {
            get { return childItemCount; }
            internal set { childItemCount = value; }
        }

        /// <summary>
        /// 是否是目录（暂存删除的元数据项也视为不可见的目录）
        /// </summary>
        public bool IsDirectory
        {
            get { return isDirectory || isStagingDeleted; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Length
        {
            get { return length; }
            internal set { length = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public long Version
        {
            get { return version; }
            internal set { version = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <returns></returns>
        public MetaItem CreateItem( MetaStoreType storeType )
        {
            if (isStaging || isStagingDeleted)
            {
                // 暂存（修订中）内容优先：返回暂存版本，并带修订中标记与基线正式版本号
                MetaItem stagingItem = new MetaItem(storeType, path, id, lcid, cultures, hash, length, stagingVersion);
                stagingItem.IsStaging = isStaging;
                stagingItem.StagingOperation = isStagingDeleted ? MetaStagingOperation.Delete : MetaStagingOperation.Set;
                stagingItem.TransactionId = transactionId;
                stagingItem.BaseVersion = version;
                stagingItem.ContentType = contentType;
                if (isStaging && stagingContent != null)
                {
                    stagingItem.SetContent(stagingContent, false);
                }
                return stagingItem;
            }

            return new MetaItem(storeType, path, id, lcid, cultures, hash, length, version);
        }
    }
}
