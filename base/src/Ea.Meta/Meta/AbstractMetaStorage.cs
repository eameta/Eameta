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
using Ea.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractMetaStorage : IMetaStorage
    {
        /// <summary>
        /// 存储类型
        /// </summary>
        public abstract MetaStoreType Type { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal abstract AbstractMetaAccessObject GetMao(IRunningContext runningContext);

        /// <summary>
        /// 获取指定路径的元数据项，找不到时抛出异常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public MetaItem Get(IRunningContext runningContext, string metaPath, bool lazyLoad)
        {
            return GetMao(runningContext).Get(metaPath, lazyLoad);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaId"></param>
        /// <returns></returns>
        public MetaItem Get(IRunningContext runningContext, Comb metaId)
        {
            return GetMao(runningContext).Get(metaId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public MetaItem GetPrevious(IRunningContext runningContext, Comb metaId, long version)
        {
            return GetMao(runningContext).GetPrevious(metaId, version);
        }

        /// <summary>
        /// 查找指定路径下是否存在元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf">是否包含自身</param>
        /// <returns></returns>
        public bool Contains(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf)
        {
            return GetMao(runningContext).Contains(metaPath, searchDepth, excludeSelf);
        }

        /// <summary>
        /// 尝试获取指定路径下的元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="lazyLoad"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, string metaPath, bool lazyLoad, out MetaItem metaItem)
        {
            AbstractMetaAccessObject mao = GetMao(runningContext);
            if (mao.Contains(metaPath, MetaSearchDepth.Self, false))
            {
                metaItem = mao.Get(metaPath, lazyLoad);
                return true;
            }

            metaItem = null;
            return false;
        }

        /// <summary>
        /// 获取指定路径下符合搜索条件的所有元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAll(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, PagingInfo pagingInfo, bool lazyLoad)
        {
            return GetMao(runningContext).Select(metaPath, searchDepth, excludeSelf, ref pagingInfo, lazyLoad);
        }

        /// <summary>
        /// 获取指定路径下符合搜索条件的所有元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="pagingInfo"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAll(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, ref PagingInfo pagingInfo, bool lazyLoad)
        {
            return GetMao(runningContext).Select(metaPath, searchDepth, excludeSelf, ref pagingInfo, lazyLoad);
        }

        #region 日志类

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public ICollection<MetaLog> GetLogs(IRunningContext runningContext, ref PagingInfo pagingInfo)
        {
            return GetMao(runningContext).GetLogs(DateTime.MinValue, DateTime.MaxValue, long.MinValue, long.MaxValue, ref pagingInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public MetaLog GetLog(IRunningContext runningContext, long version)
        {
            return GetMao(runningContext).GetLog(version);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAllHistoryItemsByVersion(IRunningContext runningContext, long version)
        {
            return GetMao(runningContext).GetAllItemsByVersion(version);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaId"></param>
        /// <returns></returns>
        public ICollection<MetaItem> GetAllHistoryItemsByMetaId(IRunningContext runningContext, Comb metaId)
        {
            return GetMao(runningContext).GetAllItemsByMetaId(metaId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public MetaItem GetHistoryItem(IRunningContext runningContext, Comb id)
        {
            return GetMao(runningContext).GetVersionedItem(id);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="searchDepth"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public List<MetaItem> GetResources(IRunningContext runningContext, string metaPath, bool excludeSelf, MetaSearchDepth searchDepth, int lcid)
        {
            return GetMao(runningContext).GetResources(metaPath, searchDepth, excludeSelf, lcid);
        }

        /// <summary>
        /// 获取指定路径的元数据项，找不到时抛出异常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public MetaItem GetResource(IRunningContext runningContext, string metaPath, int lcid)
        {
            List<MetaItem> metaItems = GetMao(runningContext).GetResources(metaPath, MetaSearchDepth.Self, false, lcid);
            if (metaItems.Count == 1)
            {
                return metaItems[0];
            }
            throw new MetaException(String.Format("Can't found meta resource({0}).", metaPath));
        }

        /// <summary>
        /// 获取下一级路径，仅在支持缓存时可以调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        public List<string> GetNextLevels(IRunningContext runningContext, string current)
        {
            return GetMao(runningContext).GetNextLevels(current);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public long GetMaxVersion(IRunningContext runningContext)
        {
            return GetMao(runningContext).GetMaxVersion();
        }

        /// <summary>
        /// 获取元数据项总数量
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetTotal(IRunningContext runningContext)
        {
            return GetMao(runningContext).GetTotal();
        }

        /// <summary>
        /// 清除所有元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        public void Clear(IRunningContext runningContext)
        {
            GetMao(runningContext).ClearAll();
        }

        /// <summary>
        /// 获取元数据节点的Hash值（该hash值包含了节点本身及下级的所有变化）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        public string GetNodeHash(IRunningContext runningContext, string metaPath)
        {
            return GetMao(runningContext).GetFullHash(metaPath);
        }

        /// <summary>
        /// 轮询数据和资源（用于元数据导出）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public List<MetaItem> PollDataAndResource(IRunningContext runningContext, ref PagingInfo pagingInfo)
        {
            return GetMao(runningContext).PollDataAndResource(runningContext, ref pagingInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public ICommand CreateSetCommand(MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            return new MetaItemSetCommand(metaItem);
        }

        /// <summary>
        /// 创建元数据删除命令（删除元数据本身以及附属资源）
        /// </summary>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        public ICommand CreateDeleteCommand(MetaItem metaItem)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            return new MetaItemDeleteCommand(metaItem.StoreType, metaItem.Path, metaItem.Lcid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oldPath"></param>
        /// <param name="newPath"></param>
        /// <returns></returns>
        public ICommand CreateChangePathCommand(string oldPath, string newPath)
        {
            ArgumentValidation.CheckEmpty(nameof(oldPath), oldPath);
            ArgumentValidation.CheckEmpty(nameof(newPath), newPath);
            return new MetaItemChangePathCommand(Type, oldPath, newPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        public ICommand CreateBatchAdd(IEnumerable<MetaItem> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return new MetaItemBatchAddCommand(Type, enumerable, true);
        }

        #region 变更事务

        /// <summary>
        /// 开启元数据变更事务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comment">任务描述</param>
        /// <returns></returns>
        public MetaTransaction BeginChangeTransaction(IRunningContext runningContext, string comment)
        {
            return GetMao(runningContext).BeginChangeTransaction(comment);
        }

        /// <summary>
        /// 获取指定标识的变更事务（找不到时返回空值）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public MetaTransaction GetChangeTransaction(IRunningContext runningContext, Comb transactionId)
        {
            return GetMao(runningContext).GetChangeTransaction(transactionId);
        }

        /// <summary>
        /// 获取指定状态的变更事务集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public ICollection<MetaTransaction> GetChangeTransactions(IRunningContext runningContext, MetaTransactionStatus? status)
        {
            return GetMao(runningContext).GetChangeTransactions(status);
        }

        /// <summary>
        /// 尝试占用（锁定）指定路径的元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        /// <param name="metaPath"></param>
        /// <param name="occupiedBy"></param>
        /// <returns></returns>
        public bool TryOccupy(IRunningContext runningContext, Comb transactionId, string metaPath, out MetaTransactionItem occupiedBy)
        {
            return GetMao(runningContext).TryOccupy(transactionId, metaPath, out occupiedBy);
        }

        /// <summary>
        /// 查找指定路径当前的有效占用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        public MetaTransactionItem FindOccupation(IRunningContext runningContext, string metaPath)
        {
            return GetMao(runningContext).FindOccupation(metaPath);
        }

        /// <summary>
        /// 获取指定事务的暂存内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public List<MetaItem> GetStagedItems(IRunningContext runningContext, Comb transactionId)
        {
            return GetMao(runningContext).GetStagedItems(transactionId);
        }

        /// <summary>
        /// 提交变更事务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        public void CommitChangeTransaction(IRunningContext runningContext, Comb transactionId)
        {
            GetMao(runningContext).CommitChangeTransaction(transactionId);
        }

        /// <summary>
        /// 放弃变更事务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        public void AbandonChangeTransaction(IRunningContext runningContext, Comb transactionId)
        {
            GetMao(runningContext).AbandonChangeTransaction(transactionId);
        }

        /// <summary>
        /// 创建事务内设置元数据项的命令
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public ICommand CreateSetTransactionCommand(MetaItem metaItem, Comb transactionId)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            return new MetaItemSetTransactionCommand(metaItem, transactionId);
        }

        /// <summary>
        /// 创建事务内删除元数据项的命令
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public ICommand CreateDeleteTransactionCommand(MetaItem metaItem, Comb transactionId)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            return new MetaItemDeleteTransactionCommand(metaItem.StoreType, metaItem.Path, metaItem.Lcid, transactionId);
        }

        #endregion
    }
}