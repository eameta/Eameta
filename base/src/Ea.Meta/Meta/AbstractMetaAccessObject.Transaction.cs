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

using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Data;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据存取对象（变更事务部分：事务、占用（锁定）、暂存（修订中）内容、提交与放弃）
    /// </summary>
    /// <remarks>
    /// 设计要点：一次批量修改元数据的任务对应一个变更事务，事务通过占用（锁定）一批元数据项，
    /// 修改结果先写入暂存区（不改变正式版本），读取时优先返回暂存版本；事务结束后一次性提交或放弃。
    /// 约定（已确认）：提交采用一次性提交（单事务内全部成功或全部失败），不做可配置分批提交与断点续跑。
    /// 约定（已确认）：不做锁有效期/心跳/超时自动释放，也不对事务表与暂存表做定期归档；
    /// 挂起的事务只能通过提交或放弃（AbandonChangeTransaction）释放占用与暂存。
    /// 约定（已确认）：改路径（ChangePath）属于非常规动作，仅作为维护元数据的特殊方法，不纳入变更事务
    /// （但仍受"写前必锁"约束：原路径或新路径被活跃事务锁定时会被拒绝）。
    /// 约定（已确认）：变更事务面向一批元数据（非单个模型），不在 PrimaryMetaModel 等模型层提供便捷方法，
    /// 由调用方在 IMetaStorage 层统一开启事务、写暂存、批量提交。
    /// 约定（已确认）：批量导入通道（BatchAdd）不加占用检查（导入属运维动作、性能优先，不因撞上被锁元数据而整批失败）；
    /// 唯一约束/索引的建立只在失败时记日志，成功不记。
    /// 实现说明：占用互斥不依赖数据库唯一约束（以"最早占用者"为胜者，非胜者自动撤销自己的占用行），
    /// 占用表 Path 上的唯一约束仅作为双保险。
    /// </remarks>
    internal abstract partial class AbstractMetaAccessObject
    {
        #region 缓存降级

        private bool disableCacheChecked;
        private bool disableCache;

        /// <summary>
        /// 当前提交事务的描述（提交期间写入版本备注）
        /// </summary>
        private string transactionComment;

        /// <summary>
        /// 是否因存在活跃变更事务（暂存内容可见）而禁用元数据缓存
        /// </summary>
        /// <returns></returns>
        private bool DisableCacheForStaging()
        {
            if (disableCacheChecked)
            {
                return disableCache;
            }

            disableCacheChecked = true;
            try
            {
                disableCache = GetChangeTransactions(MetaTransactionStatus.Active).Count > 0;
            }
            catch (Exception)
            {
                // 判断失败时按缓存可用处理，保证不影响既有功能
                disableCache = false;
            }
            return disableCache;
        }

        #endregion

        #region 变更事务

        /// <summary>
        /// 开启元数据变更事务
        /// </summary>
        /// <param name="comment">任务描述</param>
        /// <returns></returns>
        public MetaTransaction BeginChangeTransaction(string comment)
        {
            if (!String.IsNullOrEmpty(comment) && comment.Length > 140)
            {
                comment = comment.Substring(0, 140);
            }

            Comb transactionId = Comb.NewComb();
            string author = Principal.Current?.Identity?.LoginName;
            DateTime dateTime = DateTime.Now;

            Edata data = new Edata(entityConfigurator.Get(transactionEntityName));
            data.SetId(transactionId);
            data[FIELD_TRANSACTION_COMMENT] = comment;
            data[FIELD_TRANSACTION_AUTHOR] = author;
            data[FIELD_TRANSACTION_DATETIME] = dateTime;
            data[FIELD_TRANSACTION_STATUS] = (int) MetaTransactionStatus.Active;
            dao.Save(data);

            return new MetaTransaction(StoreType, transactionId, author, dateTime, comment, MetaTransactionStatus.Active);
        }

        /// <summary>
        /// 获取指定标识的变更事务（找不到时返回空值）
        /// </summary>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public MetaTransaction GetChangeTransaction(Comb transactionId)
        {
            ICriteria criteria = dao.CreateCriteria(transactionEntityName, false)
                .Add(VariableExpression.Eq(Entity.DEFAULT_FIELD_ID, transactionId));
            return ToTransaction(criteria.UniqueResult());
        }

        /// <summary>
        /// 获取指定状态的变更事务集合
        /// </summary>
        /// <param name="status">状态，为空时返回全部</param>
        /// <returns></returns>
        public ICollection<MetaTransaction> GetChangeTransactions(MetaTransactionStatus? status)
        {
            ICriteria criteria = dao.CreateCriteria(transactionEntityName, false);
            if (status.HasValue)
            {
                criteria.Add(VariableExpression.Eq(FIELD_TRANSACTION_STATUS, (int) status.Value));
            }

            List<MetaTransaction> results = new List<MetaTransaction>();
            foreach (Edata data in criteria.List())
            {
                results.Add(ToTransaction(data));
            }
            return results;
        }

        /// <summary>
        /// 获取指定标识的变更事务（不存在或已结束时抛出异常）
        /// </summary>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        protected MetaTransaction EnsureActiveTransaction(Comb transactionId)
        {
            MetaTransaction transaction = GetChangeTransaction(transactionId);
            if (transaction == null)
            {
                throw new MetaException(String.Format("找不到元数据变更事务（{0}）。", transactionId));
            }
            if (transaction.Status != MetaTransactionStatus.Active)
            {
                throw new MetaException(String.Format("元数据变更事务（{0}）已经结束（{1}），无法继续操作。", transactionId, transaction.Status));
            }
            return transaction;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private MetaTransaction ToTransaction(Edata data)
        {
            if (data == null)
            {
                return null;
            }

            return new MetaTransaction(StoreType,
                data.Id,
                data.GetString(FIELD_TRANSACTION_AUTHOR),
                data.GetDateTime(FIELD_TRANSACTION_DATETIME),
                data.GetString(FIELD_TRANSACTION_COMMENT),
                (MetaTransactionStatus) data.GetInt32(FIELD_TRANSACTION_STATUS));
        }

        /// <summary>
        /// 设置事务状态
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="status"></param>
        private void SetTransactionStatus(Comb transactionId, MetaTransactionStatus status)
        {
            Entity transactionEntity = entityConfigurator.Get(transactionEntityName);
            Edata data;
            try
            {
                data = dao.Load(new DataKey(transactionEntity.Sn, transactionId));
            }
            catch (Exception)
            {
                data = null;
            }

            if (data == null)
            {
                return;
            }

            data[FIELD_TRANSACTION_STATUS] = (int) status;
            dao.Save(data);
        }

        #endregion

        #region 占用（锁定）

        /// <summary>
        /// 查找指定路径当前的有效占用（被活跃事务锁定的信息），未被占用时返回空值
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public MetaTransactionItem FindOccupation(string localPath)
        {
            if (String.IsNullOrEmpty(localPath))
            {
                return null;
            }

            // 按占用时间（同一时刻按标识）升序取最早的一条，保证并发下"最早占用者"的判定一致
            ICriteria criteria = dao.CreateCriteria(transactionItemEntityName, false)
                .Add(VariableExpression.Eq(FIELD_ITEM_PATH, localPath))
                .AddOrder(Order.Asc(FIELD_ITEM_DATETIME))
                .AddOrder(Order.Asc(Entity.DEFAULT_FIELD_ID));
            foreach (Edata data in criteria.List())
            {
                Comb transactionId = data.GetComb(FIELD_ITEM_TRANSACTIONID);
                MetaTransaction transaction = GetChangeTransaction(transactionId);
                if (transaction != null && transaction.Status == MetaTransactionStatus.Active)
                {
                    return new MetaTransactionItem(data.Id, transactionId, data.GetComb(FIELD_ITEM_METAID), localPath, data.GetDateTime(FIELD_ITEM_DATETIME));
                }
            }
            return null;
        }

        /// <summary>
        /// 尝试占用（锁定）指定路径的元数据项
        /// </summary>
        /// <param name="transactionId"></param>
        /// <param name="localPath"></param>
        /// <param name="occupiedBy">占用失败时返回占用方信息</param>
        /// <returns></returns>
        public bool TryOccupy(Comb transactionId, string localPath, out MetaTransactionItem occupiedBy)
        {
            if (String.IsNullOrEmpty(localPath))
            {
                throw new ArgumentNullException(nameof(localPath));
            }

            EnsureActiveTransaction(transactionId);

            occupiedBy = FindOccupation(localPath);
            if (occupiedBy != null)
            {
                // 已被占用：本事务自身的占用视为成功（重复占用幂等）
                return occupiedBy.TransactionId == transactionId;
            }

            Comb metaId = ResolveMetaId(localPath);
            DateTime dateTime = DateTime.Now;

            Exception saveException = null;

            // 并发下"先查后插"存在竞态：插入可能因唯一约束失败（此时他方已占用），
            // 也可能他方在此期间已释放占用。这里最多重试几次，兼顾两种情形。
            for (int attempt = 0; attempt < 3; attempt++)
            {
                Edata data = new Edata(entityConfigurator.Get(transactionItemEntityName));
                data.SetId(Comb.NewComb());
                data[FIELD_ITEM_TRANSACTIONID] = transactionId;
                data[FIELD_ITEM_METAID] = metaId;
                data[FIELD_ITEM_PATH] = localPath;
                data[FIELD_ITEM_DATETIME] = dateTime;

                bool inserted = false;
                try
                {
                    dao.Save(data);
                    inserted = true;
                }
                catch (Exception ex)
                {
                    saveException = ex;
                }

                if (!inserted)
                {
                    MetaTransactionItem raced = FindOccupation(localPath);
                    if (raced != null)
                    {
                        occupiedBy = raced;
                        return raced.TransactionId == transactionId;
                    }

                    // 占用方已在此期间释放，重试插入
                    continue;
                }

                // 保存成功后复核：唯一约束未必生效的环境下，并发可能出现同一路径多条占用。
                // 统一以"最早占用者"为胜者，非胜者撤销自己的占用行并返回占用失败。
                MetaTransactionItem winner = FindOccupation(localPath);
                if (winner == null || winner.TransactionId == transactionId)
                {
                    occupiedBy = new MetaTransactionItem(data.Id, transactionId, metaId, localPath, dateTime);
                    return true;
                }

                data.SetStatus(DataStatus.Deleting);
                dao.Save(data);
                occupiedBy = winner;
                return false;
            }

            // 重试用尽仍无法插入：抛出最后一次的保存异常
            if (saveException != null)
            {
                throw saveException;
            }

            throw new MetaException(String.Format("占用元数据项（{0}）失败。", localPath));
        }

        /// <summary>
        /// 写前必锁：目标元数据项被活跃事务锁定时拒绝直接修改
        /// </summary>
        /// <param name="localPath"></param>
        internal void EnsureNotOccupied(string localPath)
        {
            MetaTransactionItem occupiedBy = FindOccupation(localPath);
            if (occupiedBy != null)
            {
                throw new MetaException(String.Format("元数据项（{0}）已被变更事务（{1}）锁定，无法直接修改。", localPath, occupiedBy.TransactionId));
            }
        }

        /// <summary>
        /// 释放指定事务的全部占用
        /// </summary>
        /// <param name="transactionId"></param>
        private void DeleteTransactionItems(Comb transactionId)
        {
            foreach (Edata data in dao.CreateCriteria(transactionItemEntityName, false)
                .Add(VariableExpression.Eq(FIELD_ITEM_TRANSACTIONID, transactionId))
                .List())
            {
                data.SetStatus(DataStatus.Deleting);
                dao.Save(data);
            }
        }

        #endregion

        #region 暂存（修订中）内容

        /// <summary>
        /// 在变更事务内写入元数据项（保存为暂存内容，不改变正式版本）
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="transactionId"></param>
        public void SetInTransaction(MetaItem metaItem, Comb transactionId)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);
            Check(metaItem);

            AppendStaging(metaItem.Path, metaItem.Lcid, metaItem.Content, metaItem.ContentType, MetaStagingOperation.Set, transactionId);
        }

        /// <summary>
        /// 在变更事务内删除元数据项（保存为暂存的删除操作，不改变正式版本）
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        /// <param name="transactionId"></param>
        public void RemoveInTransaction(string localPath, int lcid, Comb transactionId)
        {
            if (String.IsNullOrEmpty(localPath))
            {
                throw new ArgumentNullException(nameof(localPath));
            }

            AppendStaging(localPath, lcid, null, MetaContentType.Xml, MetaStagingOperation.Delete, transactionId);
        }

        /// <summary>
        /// 写入暂存内容
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        /// <param name="content"></param>
        /// <param name="contentType"></param>
        /// <param name="operation"></param>
        /// <param name="transactionId"></param>
        private void AppendStaging(string localPath, int lcid, string content, MetaContentType contentType, MetaStagingOperation operation, Comb transactionId)
        {
            MetaTransactionItem occupiedBy;
            if (!TryOccupy(transactionId, localPath, out occupiedBy))
            {
                throw new MetaException(String.Format("元数据项（{0}）已被变更事务（{1}）锁定，无法修改。", localPath, occupiedBy.TransactionId));
            }

            long stagingVersion = DateTimeUtil.PreciseNow().Ticks;
            long baseVersion = ResolveFormalVersion(localPath, lcid);

            Edata data = new Edata(entityConfigurator.Get(stagingEntityName));
            data.SetId(Comb.NewComb());
            data[FIELD_STAGING_TRANSACTIONID] = transactionId;
            data[FIELD_STAGING_METAID] = ResolveMetaId(localPath);
            data[FIELD_STAGING_PATH] = localPath;
            data[FIELD_STAGING_LCID] = lcid;
            data[FIELD_STAGING_CONTENT] = content;
            data[FIELD_STAGING_LENGTH] = content == null ? 0 : content.Length;
            data[FIELD_STAGING_HASH] = content == null ? null : HashUtil.Compute(MetaItem.HashType, MetaItem.BinaryFormatType, content);
            data[FIELD_STAGING_VERSION] = stagingVersion;
            data[FIELD_STAGING_BASEVERSION] = baseVersion;
            data[FIELD_STAGING_OPERATION] = (int) operation;
            data[FIELD_STAGING_CONTENTTYPE] = (int) contentType;
            dao.Save(data);

            // 局部刷新缓存，使暂存内容立即可见（不重建整个缓存）
            MetaItem stagedItem = ToStagedMetaItem(data);
            if (CacheExists())
            {
                Cache.ApplyStaging(stagedItem);
            }
        }

        /// <summary>
        /// 获取指定事务的暂存内容（每个路径+语言取最新版本）
        /// </summary>
        /// <param name="transactionId"></param>
        /// <returns></returns>
        public List<MetaItem> GetStagedItems(Comb transactionId)
        {
            Dictionary<string, Edata> latest = new Dictionary<string, Edata>();
            foreach (Edata data in dao.CreateCriteria(stagingEntityName, true)
                .Add(VariableExpression.Eq(FIELD_STAGING_TRANSACTIONID, transactionId))
                .AddOrder(Order.Asc(FIELD_STAGING_VERSION))
                .List())
            {
                latest[data.GetString(FIELD_STAGING_PATH) + "|" + data.GetInt32(FIELD_STAGING_LCID)] = data;
            }

            List<MetaItem> results = new List<MetaItem>(latest.Count);
            foreach (Edata data in latest.Values)
            {
                results.Add(ToStagedMetaItem(data));
            }
            return results;
        }

        /// <summary>
        /// 获取全部活跃事务的暂存内容（每个路径+语言取最新版本），用于缓存合成
        /// </summary>
        /// <returns></returns>
        internal List<MetaItem> GetActiveStagingItems()
        {
            HashSet<Comb> actives = new HashSet<Comb>();
            foreach (MetaTransaction transaction in GetChangeTransactions(MetaTransactionStatus.Active))
            {
                actives.Add(transaction.Id);
            }

            List<MetaItem> results = new List<MetaItem>();
            if (actives.Count == 0)
            {
                return results;
            }

            Dictionary<string, Edata> latest = new Dictionary<string, Edata>();
            foreach (Edata data in dao.CreateCriteria(stagingEntityName, true)
                .AddOrder(Order.Asc(FIELD_STAGING_VERSION))
                .List())
            {
                if (!actives.Contains(data.GetComb(FIELD_STAGING_TRANSACTIONID)))
                {
                    continue;
                }
                latest[data.GetString(FIELD_STAGING_PATH) + "|" + data.GetInt32(FIELD_STAGING_LCID)] = data;
            }

            foreach (Edata data in latest.Values)
            {
                results.Add(ToStagedMetaItem(data));
            }
            return results;
        }

        /// <summary>
        /// 把活跃事务的暂存内容叠加到元数据缓存
        /// </summary>
        /// <param name="cache"></param>
        private void AddStagedItems(MetaCache cache)
        {
            if (cache == null)
            {
                return;
            }

            foreach (MetaItem item in GetActiveStagingItems())
            {
                cache.ApplyStaging(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private MetaItem ToStagedMetaItem(Edata data)
        {
            string localPath = data.GetString(FIELD_STAGING_PATH);
            int lcid = data.GetInt32(FIELD_STAGING_LCID);
            string hash = data.GetString(FIELD_STAGING_HASH);
            int length = data.GetInt32(FIELD_STAGING_LENGTH);
            long version = data.GetInt64(FIELD_STAGING_VERSION);

            MetaItem item = new MetaItem(StoreType, localPath, data.GetComb(FIELD_STAGING_METAID), lcid, null, hash, length, version);
            item.IsStaging = true;
            item.TransactionId = data.GetComb(FIELD_STAGING_TRANSACTIONID);
            item.BaseVersion = data.GetInt64(FIELD_STAGING_BASEVERSION);
            item.ContentType = (MetaContentType) data.GetInt32(FIELD_STAGING_CONTENTTYPE);
            item.StagingOperation = (MetaStagingOperation) data.GetInt32(FIELD_STAGING_OPERATION);

            string content = data.GetString(FIELD_STAGING_CONTENT);
            if (content != null)
            {
                item.SetContent(content, false);
            }
            return item;
        }

        /// <summary>
        /// 删除指定事务的暂存内容
        /// </summary>
        /// <param name="transactionId"></param>
        private void DeleteStagedItems(Comb transactionId)
        {
            foreach (Edata data in dao.CreateCriteria(stagingEntityName, false)
                .Add(VariableExpression.Eq(FIELD_STAGING_TRANSACTIONID, transactionId))
                .List())
            {
                data.SetStatus(DataStatus.Deleting);
                dao.Save(data);
            }
        }

        /// <summary>
        /// 获取指定路径正式版本的元数据项标识（不存在时返回空标识）
        /// </summary>
        /// <param name="localPath"></param>
        /// <returns></returns>
        private Comb ResolveMetaId(string localPath)
        {
            ICriteria criteria = dao.CreateCriteria(EntityName, true)
                .Add(VariableExpression.Eq(FIELD_PATH, localPath))
                .Add(VariableExpression.Eq(FIELD_LCID, 0));
            Edata data = criteria.First();
            return data == null ? Comb.Empty : data.Id;
        }

        /// <summary>
        /// 获取指定路径正式版本的版本号（不存在时返回 0）
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="lcid"></param>
        /// <returns></returns>
        private long ResolveFormalVersion(string localPath, int lcid)
        {
            ICriteria criteria = dao.CreateCriteria(EntityName, true)
                .Add(VariableExpression.Eq(FIELD_PATH, localPath))
                .Add(VariableExpression.Eq(FIELD_LCID, lcid));
            Edata data = criteria.First();
            return data == null ? 0L : data.GetInt64(FIELD_VERSION);
        }

        #endregion

        #region 提交与放弃

        /// <summary>
        /// 提交变更事务：把暂存内容一次性写入正式版本（单事务内完成，要么全部成功要么全部失败）
        /// </summary>
        /// <param name="transactionId"></param>
        public void CommitChangeTransaction(Comb transactionId)
        {
            MetaTransaction transaction = EnsureActiveTransaction(transactionId);
            List<MetaItem> stagedItems = GetStagedItems(transactionId);

            // 基线校验：暂存内容所基于的正式版本必须与当前正式版本一致，防止覆盖他人修改
            foreach (MetaItem item in stagedItems)
            {
                if (item.StagingOperation == MetaStagingOperation.Delete)
                {
                    continue;
                }

                long currentVersion = ResolveFormalVersion(item.Path, item.Lcid);
                if (item.BaseVersion != currentVersion)
                {
                    throw new MetaException(String.Format("元数据项（{0}）的正式版本已变化（基线版本 {1}，当前版本 {2}），提交被拒绝。", item.Path, item.BaseVersion, currentVersion));
                }
            }

            transactionComment = transaction.Comment;
            using (ITransaction scope = BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    foreach (MetaItem item in stagedItems)
                    {
                        if (item.StagingOperation == MetaStagingOperation.Delete)
                        {
                            InnerRemove(item.Path, item.Lcid, true);
                        }
                        else
                        {
                            InnerSet(item, true);
                        }
                    }

                    DeleteStagedItems(transactionId);
                    DeleteTransactionItems(transactionId);
                    SetTransactionStatus(transaction.Id, MetaTransactionStatus.Committed);
                    scope.Commit();
                }
                catch
                {
                    // 提交失败时保留暂存与占用，允许修正后重试
                    scope.Rollback();
                    transactionComment = null;
                    throw;
                }
            }

            ReleaseCache();
            transactionComment = null;
        }

        /// <summary>
        /// 放弃变更事务：丢弃暂存内容并释放占用（事务记录保留审计）
        /// </summary>
        /// <param name="transactionId"></param>
        public void AbandonChangeTransaction(Comb transactionId)
        {
            MetaTransaction transaction = GetChangeTransaction(transactionId);
            if (transaction == null)
            {
                throw new MetaException(String.Format("找不到元数据变更事务（{0}）。", transactionId));
            }
            if (transaction.Status != MetaTransactionStatus.Active)
            {
                // 已经结束的事务无需重复放弃
                return;
            }

            using (ITransaction scope = BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    DeleteStagedItems(transactionId);
                    DeleteTransactionItems(transactionId);
                    SetTransactionStatus(transaction.Id, MetaTransactionStatus.Abandoned);
                    scope.Commit();
                }
                catch
                {
                    scope.Rollback();
                    throw;
                }
            }

            ReleaseCache();
        }

        #endregion
    }
}
