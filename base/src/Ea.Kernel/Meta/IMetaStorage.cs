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
    /// 元数据存储器
    /// </summary>
    public interface IMetaStorage
    {
        /// <summary>
        /// 存储类型
        /// </summary>
        MetaStoreType Type { get; }

        /// <summary>
        /// 获取指定路径的元数据项，找不到时抛出异常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="lazyLoad"></param>
        /// <returns></returns>
        MetaItem Get(IRunningContext runningContext, string metaPath, bool lazyLoad);

        /// <summary>
        /// 获取指定Id的元数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaId"></param>
        /// <returns></returns>
        MetaItem Get(IRunningContext runningContext, Comb metaId);

        /// <summary>
        /// 获取指定元数据Id的指定版本的上一版本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaId"></param>
        /// <param name="version">版本</param>
        /// <returns></returns>
        MetaItem GetPrevious(IRunningContext runningContext, Comb metaId, long version);

        /// <summary>
        /// 查找指定路径下是否存在元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="searchDepth"></param>
        /// <param name="excludeSelf">是否包含下级元数据项</param>
        /// <returns></returns>
        bool Contains(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf);

        /// <summary>
        /// 尝试获取指定路径下的元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="lazyLoad"></param>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, string metaPath, bool lazyLoad, out MetaItem metaItem);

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
        ICollection<MetaItem> GetAll(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, PagingInfo pagingInfo, bool lazyLoad);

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
        ICollection<MetaItem> GetAll(IRunningContext runningContext, string metaPath, MetaSearchDepth searchDepth, bool excludeSelf, ref PagingInfo pagingInfo, bool lazyLoad);

        #region 日志

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        ICollection<MetaLog> GetLogs(IRunningContext runningContext, ref PagingInfo pagingInfo);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        MetaLog GetLog(IRunningContext runningContext, long version);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        ICollection<MetaItem> GetAllHistoryItemsByVersion(IRunningContext runningContext, long version);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaId"></param>
        /// <returns></returns>
        ICollection<MetaItem> GetAllHistoryItemsByMetaId(IRunningContext runningContext, Comb metaId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id">历史版本Id（注意不是MetaId）</param>
        /// <returns></returns>
        MetaItem GetHistoryItem(IRunningContext runningContext, Comb id);

        #endregion

        #region 尝试获取元数据资源项

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="searchDepth"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        List<MetaItem> GetResources(IRunningContext runningContext, string metaPath, bool excludeSelf, MetaSearchDepth searchDepth, int lcid);

        /// <summary>
        /// 获取指定路径的元数据资源项，找不到时抛出异常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        MetaItem GetResource(IRunningContext runningContext, string metaPath, int lcid);

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        List<string> GetNextLevels(IRunningContext runningContext, string current);

        /// <summary>
        /// 获取元数据项总数量
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        int GetTotal(IRunningContext runningContext);

        /// <summary>
        /// 清除所有元数据项（用于导入应用包前整体替换，不视为删除操作，不更新最高版本）
        /// </summary>
        /// <param name="runningContext"></param>
        void Clear(IRunningContext runningContext);

        /// <summary>
        /// 获取元数据节点的Hash值（该hash值包含了节点本身及下级的所有变化）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        string GetNodeHash(IRunningContext runningContext, string metaPath);

        /// <summary>
        /// 获取最高版本号（包含删除等变更：删除时通过内部标记项 __LATEST_DELETED__ 记录删除动作的版本，
        /// 因此删除元数据后最高版本仍会前进，不会回退或停滞）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        long GetMaxVersion(IRunningContext runningContext);

        /// <summary>
        /// 轮询数据和资源（用于元数据导出）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        List<MetaItem> PollDataAndResource(IRunningContext runningContext, ref PagingInfo pagingInfo);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        ICommand CreateSetCommand(MetaItem metaItem);

        /// <summary>
        /// 创建元数据删除命令（删除元数据本身以及附属资源）
        /// </summary>
        /// <param name="metaItem"></param>
        /// <returns></returns>
        ICommand CreateDeleteCommand(MetaItem metaItem);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oldPath"></param>
        /// <param name="newPath"></param>
        /// <returns></returns>
        ICommand CreateChangePathCommand(string oldPath, string newPath);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        ICommand CreateBatchAdd(IEnumerable<MetaItem> enumerable);

        #region 变更事务

        /// <summary>
        /// 开启元数据变更事务（一次批量修改元数据的任务对应一个事务）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comment">任务描述</param>
        /// <returns></returns>
        MetaTransaction BeginChangeTransaction(IRunningContext runningContext, string comment);

        /// <summary>
        /// 获取指定标识的变更事务（找不到时返回空值）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        MetaTransaction GetChangeTransaction(IRunningContext runningContext, Comb transactionId);

        /// <summary>
        /// 获取指定状态的变更事务集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="status">状态，为空时返回全部</param>
        /// <returns></returns>
        ICollection<MetaTransaction> GetChangeTransactions(IRunningContext runningContext, MetaTransactionStatus? status);

        /// <summary>
        /// 尝试占用（锁定）指定路径的元数据项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        /// <param name="metaPath"></param>
        /// <param name="occupiedBy">占用失败时返回占用方信息</param>
        /// <returns></returns>
        bool TryOccupy(IRunningContext runningContext, Comb transactionId, string metaPath, out MetaTransactionItem occupiedBy);

        /// <summary>
        /// 查找指定路径当前的有效占用（被活跃事务锁定的信息），未被占用时返回空值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaPath"></param>
        /// <returns></returns>
        MetaTransactionItem FindOccupation(IRunningContext runningContext, string metaPath);

        /// <summary>
        /// 获取指定事务的暂存（修订中）内容（每个路径取最新版本）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        List<MetaItem> GetStagedItems(IRunningContext runningContext, Comb transactionId);

        /// <summary>
        /// 提交变更事务（把暂存内容一次性写入正式版本）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        void CommitChangeTransaction(IRunningContext runningContext, Comb transactionId);

        /// <summary>
        /// 放弃变更事务（丢弃暂存内容并释放占用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="transactionId"></param>
        void AbandonChangeTransaction(IRunningContext runningContext, Comb transactionId);

        /// <summary>
        /// 创建事务内设置元数据项的命令（修改结果保存为暂存内容）
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        ICommand CreateSetTransactionCommand(MetaItem metaItem, Comb transactionId);

        /// <summary>
        /// 创建事务内删除元数据项的命令（删除结果保存为暂存内容）
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        ICommand CreateDeleteTransactionCommand(MetaItem metaItem, Comb transactionId);

        #endregion
    }
}