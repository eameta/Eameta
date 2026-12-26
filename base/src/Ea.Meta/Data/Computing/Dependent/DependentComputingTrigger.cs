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
using System.Runtime.CompilerServices;
using System.Text;
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DependentComputingTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 引用相等比较器：以命令对象引用区分不同保存命令
        /// </summary>
        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            public static readonly ReferenceComparer Instance = new ReferenceComparer();

            public new bool Equals(object x, object y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(object obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }

        /// <summary>
        /// 当前命令内已处理的来源数据键，用于同一模型多个监听组命中同一来源时去重
        /// </summary>
        private sealed class ProcessedCommandState
        {
            public readonly Dictionary<Comb, HashSet<DataKey>> Keys = new Dictionary<Comb, HashSet<DataKey>>();
        }

        private static readonly object NullCommand = new object();

        private static readonly ConditionalWeakTable<IRunningContext, Dictionary<object, ProcessedCommandState>> ProcessedSources =
            new ConditionalWeakTable<IRunningContext, Dictionary<object, ProcessedCommandState>>();

        private readonly DependentComputing computing;
        private readonly JoinEntityFieldBits listenFieldBits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataStatus"></param>
        /// <param name="computing"></param>
        /// <param name="listenFieldBits"></param>
        public DependentComputingTrigger(Comb id, DataStatus dataStatus, DependentComputing computing, JoinEntityFieldBits listenFieldBits)
            : base(id, (listenFieldBits == null ? computing.SourceEntityName: listenFieldBits.Entity.Name), dataStatus, listenFieldBits?.Bits, DataTriggerStage.After)
        {
            this.computing = computing;
            this.listenFieldBits = listenFieldBits;
            SourceMetaModel = computing;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return computing.GetDesigningDisplayName(runningContext) ?? base.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="comments"></param>
        protected override void AddDesigningComment(IRunningContext runningContext, List<string> comments)
        {
            base.AddDesigningComment(runningContext, comments);

            if (listenFieldBits != null)
            {
                comments.Add(string.Format("侦听字段：{0}", CUtil.Join(listenFieldBits.Bits.GetFieldNames(), Formatter.COMMA_SPACE)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="listened"></param>
        protected override void Trigger(IRunningContext runningContext, Edata listened)
        {
            switch (listened.Status)
            {
                case DataStatus.New:
                    EnsureExistingOrNone(runningContext, computing, listened);
                    break;

                case DataStatus.Deleting:
                    EnsureDeletingOrNone(runningContext, computing, listened);
                    break;

                case DataStatus.Existing:
                    // previousSource 取自 listened.GetOriginal()；若其线索/条件引用的来源 LOB 字段未随本次数据加载，
                    // 平台当前没有按字段回读历史旧 LOB 的入口，旧值可能不可用，此处沿用已加载快照。
                    Dictionary<DataKey, Edata> previousSources = new Dictionary<DataKey, Edata>();
                    foreach (Edata previousSource in GetSources(runningContext, listened.GetOriginal()))
                    {
                        if (previousSource != null)
                        {
                            previousSources[previousSource.DataKey] = previousSource;
                        }
                    }

                    HashSet<DataKey> processedSources = new HashSet<DataKey>();
                    foreach (Edata source in GetSources(runningContext, listened))
                    {
                        if (source == null)
                        {
                            continue;
                        }

                        Edata previous;
                        if (previousSources.TryGetValue(source.DataKey, out previous))
                        {
                            previousSources.Remove(source.DataKey);
                        }
                        else
                        {
                            previous = null;
                        }

                        if (!source.DataKey.IsEmpty)
                        {
                            if (!processedSources.Add(source.DataKey))
                            {
                                continue;
                            }
                            // 同表可能存在多个监听组（如根字段与自关联字段）同时命中，按当前命令内同一模型同一来源只处理一次
                            if (!TryMarkSourceProcessed(runningContext, computing, source))
                            {
                                continue;
                            }
                        }

                        EnsureExistingOrDeleting(runningContext, computing, source, previous);
                    }

                    // 仅存在于修改前来源列表中的数据：清理其残留目标
                    foreach (Edata previousSource in previousSources.Values)
                    {
                        EnsureDeleting(runningContext, computing, previousSource);
                    }
                    break;

                default:
                    throw new NotSupportedException();
            }
        }

        /// <summary>
        /// 标记来源数据在当前命令中已被当前联动模型处理；同一命令内多个监听组命中同一来源时返回 false
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        private static bool TryMarkSourceProcessed(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            if (runningContext == null || computing == null || source == null || source.DataKey.IsEmpty)
            {
                return true;
            }

            Dictionary<object, ProcessedCommandState> commands = ProcessedSources.GetValue(runningContext,
                delegate { return new Dictionary<object, ProcessedCommandState>(ReferenceComparer.Instance); });
            lock (commands)
            {
                object currentCommand = runningContext.GetCurrentExecuting() ?? NullCommand;
                ProcessedCommandState state;
                if (!commands.TryGetValue(currentCommand, out state))
                {
                    state = new ProcessedCommandState();
                    commands.Add(currentCommand, state);
                }

                HashSet<DataKey> keys;
                if (!state.Keys.TryGetValue(computing.Id, out keys))
                {
                    keys = new HashSet<DataKey>();
                    state.Keys.Add(computing.Id, keys);
                }
                return keys.Add(source.DataKey);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private IEnumerable<Edata> GetSources(IRunningContext runningContext, Edata data)
        {
            if (data == null)
            {
                return new Edata[0];
            }
            if (data.Entity.HasIdField && data.DataKey.IsEmpty)
            {
                return new Edata[0];
            }
            if (listenFieldBits == null || listenFieldBits.JoinSequence == null || listenFieldBits.JoinSequence.IsEmpty)
            {
                return new Edata[] { data };
            }

            JoinSequence joinSequence = listenFieldBits.JoinSequence.Reverse();
            return joinSequence.Inquiry(runningContext, data, null);
        }

        /// <summary>
        /// 确保依存目标数据存在或不存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureExistingOrDeleting(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            EnsureExistingOrDeleting(runningContext, computing, source, null);
        }

        /// <summary>
        /// 确保依存目标数据存在或不存在（支持修改前来源，用于同步旧线索字段值的目标）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="previousSource"></param>
        internal static void EnsureExistingOrDeleting(IRunningContext runningContext, DependentComputing computing, Edata source, Edata previousSource)
        {
            Edata currentSource;
            if (!TryLockSource(runningContext, computing, source, out currentSource))
            {
                return;
            }
            EnsureExistingOrDeletingLocked(runningContext, computing, currentSource, previousSource);
        }

        /// <summary>
        /// 在来源行已加锁且已刷新快照的前提下确保依存目标存在或不存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="previousSource"></param>
        internal static void EnsureExistingOrDeletingLocked(IRunningContext runningContext, DependentComputing computing, Edata source, Edata previousSource)
        {
            if (computing.EvaluateSourceCondition(runningContext, source))
            {
                EnsureExistingLocked(runningContext, computing, source, previousSource);
            }
            else
            {
                EnsureDeletingLocked(runningContext, computing, source, previousSource);
            }
        }

        /// <summary>
        /// 确保依存目标数据存在或无动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureExistingOrNone(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            Edata currentSource;
            if (!TryLockSource(runningContext, computing, source, out currentSource))
            {
                return;
            }
            if (computing.EvaluateSourceCondition(runningContext, currentSource))
            {
                EnsureExistingLocked(runningContext, computing, currentSource, null);
            }
        }

        /// <summary>
        /// 确保来源数据的依存目标数据全部删除或无动作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureDeletingOrNone(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            // 来源数据删除时按 TargetIdCite 清理全部依存目标，覆盖旧线索字段值残留
            EnsureDeletingByCite(runningContext, computing, source);
        }

        /// <summary>
        /// 按 TargetIdCite 条件删除来源数据的全部依存目标
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureDeletingByCite(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            List<Edata> targets = computing.GetTargetsByCite(runningContext, source);
            DeleteTargets(runningContext, targets);
        }

        /// <summary>
        /// 确保依存目标数据存在（支持修改前来源）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="previousSource"></param>
        internal static void EnsureExisting(IRunningContext runningContext, DependentComputing computing, Edata source, Edata previousSource)
        {
            Edata currentSource;
            if (!TryLockSource(runningContext, computing, source, out currentSource))
            {
                return;
            }
            EnsureExistingLocked(runningContext, computing, currentSource, previousSource);
        }

        /// <summary>
        /// 在来源行已加锁的前提下确保依存目标数据存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="previousSource"></param>
        private static void EnsureExistingLocked(IRunningContext runningContext, DependentComputing computing, Edata source, Edata previousSource)
        {
            List<Edata> targets = computing.GetTargetsByCondition(runningContext, source);
            if (previousSource != null)
            {
                AppendDistinctTargets(targets, computing.GetTargetsByCondition(runningContext, previousSource));
            }
            if (targets.Count == 0)
            {
                AppendDistinctTargets(targets, computing.GetTargetsByCite(runningContext, source));
            }

            Edata target = computing.SelectPrimaryTarget(runningContext, targets);
            if (target == null)
            {
                target = new Edata(computing.TargetBentity.Entity);
                target.SetId(Comb.NewComb());
                runningContext.EnsureDataIsland().Create(target.DataKey);
                computing.TargetBentity.FillInitialValue(runningContext, target);
            }

            try
            {
                FillAndSaveTarget(runningContext, computing, source, target);
            }
            catch (Exception ex) when (IsUniqueConflict(ex))
            {
                if (!CanRetryUniqueConflict(runningContext))
                {
                    // 事务中唯一冲突（尤其 PostgreSQL 事务进入 aborted 状态）无法在当前事务内安全重试，抛出并发冲突由外层回滚后重试
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputingTrigger_ConcurrentTargetConflict, target.DataKey), ex);
                }

                // 非事务上下文（语句自动提交）：失败插入已回滚，可重查已有目标并重试一次
                try
                {
                    List<Edata> retryTargets = computing.GetTargetsByCite(runningContext, source);
                    AppendDistinctTargets(retryTargets, computing.GetTargetsByCondition(runningContext, source));
                    Edata existing = computing.SelectPrimaryTarget(runningContext, retryTargets);
                    if (existing == null || existing.DataKey == target.DataKey)
                    {
                        throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputingTrigger_ConcurrentTargetConflict, target.DataKey), ex);
                    }

                    FillAndSaveTarget(runningContext, computing, source, existing);
                }
                catch (EaException)
                {
                    throw;
                }
                catch (Exception retryEx)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputingTrigger_ConcurrentTargetConflict, target.DataKey), retryEx);
                }
            }
        }

        /// <summary>
        /// 对来源数据行加更新锁并刷新为锁定后的来源快照；有标识但查不到来源行（已被删除）时返回 false，避免沿用过期快照继续处理
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="refreshedSource"></param>
        /// <returns></returns>
        private static bool TryLockSource(IRunningContext runningContext, DependentComputing computing, Edata source, out Edata refreshedSource)
        {
            refreshedSource = source;
            if (source == null)
            {
                return false;
            }

            Edata lockedSource = LockSourceRow(runningContext, computing, source);
            if (lockedSource != null)
            {
                refreshedSource = lockedSource;
                return true;
            }

            if (source.Entity != null && source.Entity.HasIdField && !source.DataKey.IsEmpty)
            {
                // 有标识但锁定查询未找到来源行，说明来源已被删除，不得再用旧快照继续生成/更新目标
                return false;
            }

            // 无标识字段的来源表无法按行加锁，沿用原处理
            return true;
        }

        /// <summary>
        /// 对来源数据行加更新锁并返回锁定后的来源数据，串行化同一来源的并发重算
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        internal static Edata LockSourceRow(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            if (source == null || !source.Entity.HasIdField || source.DataKey.IsEmpty)
            {
                return null;
            }

            Entity sourceEntity = computing.SourceBentity != null ? computing.SourceBentity.Entity : source.Entity;
            if (sourceEntity == null || !sourceEntity.HasIdField)
            {
                return null;
            }

            Edata lockedSource = runningContext.Actuator<IDao>().CreateCriteria(computing.SourceEntityName, false)
                .Add(VariableExpression.Eq(sourceEntity.IdField.Name, source.Id))
                .SetLockOptions(new LockOptions(LockType.Update, LockConflictSolution.None))
                .UniqueResult();
            if (lockedSource == null)
            {
                return null;
            }

            MergeSourceLobFields(runningContext, computing, sourceEntity, lockedSource);
            return lockedSource;
        }

        /// <summary>
        /// 按需加载并合并来源行中本模型实际引用的 LOB 字段；模型不需要 LOB 字段时不读取 LOB
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="sourceEntity"></param>
        /// <param name="lockedSource"></param>
        private static void MergeSourceLobFields(IRunningContext runningContext, DependentComputing computing, Entity sourceEntity, Edata lockedSource)
        {
            IList<EntityField> lobFields = computing.GetSourceLobFields();
            if (lobFields == null || lobFields.Count == 0)
            {
                return;
            }

            Edata lobSource = runningContext.Actuator<IDao>().CreateCriteria(computing.SourceEntityName, true)
                .Add(VariableExpression.Eq(sourceEntity.IdField.Name, lockedSource.Id))
                .UniqueResult();
            if (lobSource == null)
            {
                return;
            }

            foreach (EntityField field in lobFields)
            {
                lockedSource[field.Index] = lobSource[field.Index];
            }
        }

        /// <summary>
        /// 装填并保存目标数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        private static void FillAndSaveTarget(IRunningContext runningContext, DependentComputing computing, Edata source, Edata target)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, computing.ExpressionResource);
            expressionContext.VariableSources.Set(computing.SourceSourcePrefix, source);
            expressionContext.VariableSources.Set(computing.TargetSourcePrefix, target);
            // 装填前先确保目标引用字段指向来源，供装填项与先决条件引用
            target.SetDataKey(computing.TargetIdCiteBfield.EntityIdCite, source.DataKey);
            if (computing.Filling != null)
            {
                // 装填项先决条件不满足时保留目标字段旧值（BentityFilling.Fill 的约定），此处不额外清空
                computing.Filling.Fill(runningContext, expressionContext);
            }
            computing.FillClueTargets(runningContext, target, expressionContext);
            // 装填后再次确保目标引用字段指向来源，防止装填项覆盖引用字段
            target.SetDataKey(computing.TargetIdCiteBfield.EntityIdCite, source.DataKey);

            if (target.IsUpdated())
            {
                EdataCommand.Execute(runningContext, target, computing.GetCheckVersionFieldNames(runningContext));
            }
        }

        /// <summary>
        /// 唯一冲突后是否可在当前上下文内重试：事务中不可重试（需外层回滚后重试），非事务（自动提交）可重试
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal static bool CanRetryUniqueConflict(IRunningContext runningContext)
        {
            return runningContext == null || !runningContext.IsInTransaction;
        }

        /// <summary>
        /// 判断异常链是否为唯一约束冲突
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        private static bool IsUniqueConflict(Exception ex)
        {
            for (Exception current = ex; current != null; current = current.InnerException)
            {
                // 优先按驱动异常的属性识别（避免依赖数据库本地化消息文本）
                Type type = current.GetType();
                PropertyInfo numberProperty = type.GetProperty("Number");
                if (numberProperty != null && numberProperty.PropertyType == typeof(int))
                {
                    int number = (int)numberProperty.GetValue(current);
                    if (number == 2601 || number == 2627 || number == 1062)
                    {
                        return true;
                    }
                }
                PropertyInfo sqlStateProperty = type.GetProperty("SqlState");
                if (sqlStateProperty != null && String.Equals(sqlStateProperty.GetValue(current) as string, "23505", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                string message = current.Message ?? String.Empty;
                if (message.IndexOf("unique", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("duplicate", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("唯一", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("重复", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("23505", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("2601", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("2627", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("1062", StringComparison.OrdinalIgnoreCase) >= 0
                    || message.IndexOf("ORA-00001", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 合并去重目标列表
        /// </summary>
        /// <param name="targets"></param>
        /// <param name="additional"></param>
        private static void AppendDistinctTargets(List<Edata> targets, List<Edata> additional)
        {
            if (additional == null)
            {
                return;
            }

            foreach (Edata target in additional)
            {
                if (target == null)
                {
                    continue;
                }

                bool existed = false;
                foreach (Edata existing in targets)
                {
                    if (existing.DataKey == target.DataKey)
                    {
                        existed = true;
                        break;
                    }
                }

                if (!existed)
                {
                    targets.Add(target);
                }
            }
        }

        /// <summary>
        /// 确保依存目标数据存在
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureExisting(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            EnsureExisting(runningContext, computing, source, null);
        }

        /// <summary>
        /// 确保依存目标数据不存在（删除）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        internal static void EnsureDeleting(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            EnsureDeleting(runningContext, computing, source, null);
        }

        /// <summary>
        /// 确保依存目标数据不存在（删除），合并当前线索条件、旧线索条件与 TargetIdCite 条件的命中结果
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="previousSource"></param>
        internal static void EnsureDeleting(IRunningContext runningContext, DependentComputing computing, Edata source, Edata previousSource)
        {
            Edata currentSource;
            if (!TryLockSource(runningContext, computing, source, out currentSource))
            {
                return;
            }
            EnsureDeletingLocked(runningContext, computing, currentSource, previousSource);
        }

        /// <summary>
        /// 在来源行已加锁的前提下确保依存目标数据不存在（删除）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        /// <param name="previousSource"></param>
        private static void EnsureDeletingLocked(IRunningContext runningContext, DependentComputing computing, Edata source, Edata previousSource)
        {
            List<Edata> targets = computing.GetTargetsByCondition(runningContext, source);
            if (previousSource != null)
            {
                AppendDistinctTargets(targets, computing.GetTargetsByCondition(runningContext, previousSource));
            }
            AppendDistinctTargets(targets, computing.GetTargetsByCite(runningContext, source));
            DeleteTargets(runningContext, targets);
        }

        /// <summary>
        /// 逐个删除目标数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targets"></param>
        private static void DeleteTargets(IRunningContext runningContext, List<Edata> targets)
        {
            foreach (Edata target in targets)
            {
                EdataDeleteCommand.Execute(runningContext, target.DataKey);
            }
        }
    }
}
