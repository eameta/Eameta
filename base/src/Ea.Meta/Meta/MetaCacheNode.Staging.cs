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

namespace Ea.Meta
{
    /// <summary>
    /// 元数据缓存节点（暂存部分：记录未提交的修订内容，使读取优先返回暂存版本）
    /// </summary>
    sealed partial class MetaCacheNode
    {
        private bool isStaging;
        private bool isStagingDeleted;
        private Comb transactionId;
        private long baseVersion;
        private string stagingContent;
        private long stagingVersion;
        private MetaContentType contentType = MetaContentType.Xml;

        /// <summary>
        /// 是否存在未提交的暂存（修订中）内容
        /// </summary>
        public bool IsStaging
        {
            get { return isStaging; }
        }

        /// <summary>
        /// 是否被暂存（未提交）删除
        /// </summary>
        public bool IsStagingDeleted
        {
            get { return isStagingDeleted; }
        }

        /// <summary>
        /// 暂存内容所属的变更事务
        /// </summary>
        public Comb TransactionId
        {
            get { return transactionId; }
        }

        /// <summary>
        /// 暂存内容所基于的正式版本号
        /// </summary>
        public long BaseVersion
        {
            get { return baseVersion; }
        }

        /// <summary>
        /// 暂存内容
        /// </summary>
        public string StagingContent
        {
            get { return stagingContent; }
        }

        /// <summary>
        /// 暂存版本号
        /// </summary>
        public long StagingVersion
        {
            get { return stagingVersion; }
        }

        /// <summary>
        /// 暂存内容的内容类型
        /// </summary>
        public MetaContentType ContentType
        {
            get { return contentType; }
        }

        /// <summary>
        /// 应用暂存内容
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="baseVersion"></param>
        /// <param name="stagingVersion"></param>
        /// <param name="content"></param>
        /// <param name="contentType"></param>
        /// <param name="deleted"></param>
        internal void ApplyStaging(int itemLcid, Comb transactionId, long baseVersion, long stagingVersion, string content, MetaContentType contentType, bool deleted)
        {
            if (itemLcid != 0)
            {
                // 资源项不叠加到数据项节点，避免资源 XML 覆盖数据项内容
                return;
            }

            this.transactionId = transactionId;
            this.baseVersion = baseVersion;
            this.stagingVersion = stagingVersion;
            this.stagingContent = content;
            this.contentType = contentType;
            this.isStaging = !deleted;
            this.isStagingDeleted = deleted;
        }

        /// <summary>
        /// 清除暂存内容
        /// </summary>
        internal void ClearStaging()
        {
            isStaging = false;
            isStagingDeleted = false;
            transactionId = Comb.Empty;
            baseVersion = 0;
            stagingContent = null;
            stagingVersion = 0;
            contentType = MetaContentType.Xml;
        }
    }
}
