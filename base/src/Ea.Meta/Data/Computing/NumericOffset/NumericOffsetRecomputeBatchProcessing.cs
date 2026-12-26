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

using Ea.Batch;
using Ea.Data.Command;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 重算数值偏移后台任务
    /// </summary>
    /// <remarks>
    /// Create 通过 IDatabaseLockService 按目标实体获取任务级互斥锁，只用于跨进程/多实例防止并发批处理，不替代事务；
    /// DealWithItemImpl 继续在事务内逐行使用 LockOptions(LockType.Update) 锁定目标行并依赖目标字段旧值检查回滚冲突。
    /// SQL Server/PostgreSQL 在事务内使用事务级锁，MySQL 使用会话锁并在 Dispose 释放，SQLite 等降级为进程内锁。
    /// </remarks>
    [XmlSerializable]
    [GuidAttribute("a41c7403-1a98-468b-90ec-e70227b1fe0e")] //03741ca4981a8b4690ece70227b1fe0e
    public sealed class NumericOffsetRecomputeBatchProcessing : EdataBatchProcessing
    {
        private const string COMMENT_PREFIX = "NumericOffsetRecompute:";
        private static readonly object CreateLock = new object();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public static NumericOffsetRecomputeBatchProcessing Create(IRunningContext runningContext, int pageSize, ICriteria criteria)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            string targetEntityName = criteria.EntityName;
            using (IDatabaseLockHandle lockHandle = DatabaseLockService.Default.TryAcquire(
                runningContext,
                NumericOffsetTarget.GetBatchProcessingLockResourceName(targetEntityName),
                TimeSpan.FromSeconds(10)))
            {
                if (lockHandle == null)
                {
                    throw new EaException(Formatter.String(
                        Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetBatchProcessing_TaskRunning,
                        targetEntityName));
                }

                lock (CreateLock)
                {
                    EnsureNoRunningTask(runningContext, targetEntityName);
                    NumericOffsetRecomputeBatchProcessing task = EdataBatchProcessing.Create<NumericOffsetRecomputeBatchProcessing>(runningContext, delegate (NumericOffsetRecomputeBatchProcessing created)
                    {
                        created.Comment = COMMENT_PREFIX + targetEntityName;
                        // 准备完成前 ItemTotal=0 会被 EnsureNoRunningTask 判为非活跃；创建时先占位为 1，Prepare 后再写入实际总数
                        created.RunInfo.ItemTotal = 1;
                    });
                    try
                    {
                        return (NumericOffsetRecomputeBatchProcessing)Prepare(runningContext, task.Id, pageSize, null, criteria);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            task.RunInfo.IsError = true;
                            task.RunInfo.ErrorMsg = ex.Message;
                            task.Save(runningContext);
                        }
                        catch
                        {
                            // 清理失败不覆盖 Prepare 的原始异常
                        }
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 检查目标表是否已有未完成的数值偏移重算任务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetEntityName"></param>
        private static void EnsureNoRunningTask(IRunningContext runningContext, string targetEntityName)
        {
            BatchProcessingBentitySpec spec = BentitySpec.Get<BatchProcessingBentitySpec>(runningContext);
            if (String.IsNullOrEmpty(spec.EntityName))
            {
                return;
            }

            Expression activeCondition = new LtExpression(
                new VariableExpression(new VariableName(null, null, spec.ItemCompletedCountBfield.EntityFieldName)),
                new VariableExpression(new VariableName(null, null, spec.ItemTotalBfield.EntityFieldName)));
            List<Edata> runningTasks = runningContext.Actuator<IDao>().CreateCriteria(spec.EntityName)
                .Add(VariableExpression.Eq(spec.CommentBfield.EntityFieldName, COMMENT_PREFIX + targetEntityName))
                .Add(VariableExpression.Eq(spec.IsErrorBfield.EntityFieldName, false))
                .Add(activeCondition, true)
                .List();
            if (runningTasks.Count > 0)
            {
                throw new EaException(Formatter.String(
                    Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetBatchProcessing_TaskRunning,
                    targetEntityName));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            NumericOffsetComputing.EnsureInTransaction(runningContext, Resources.Ex_Ea_Data_Computing_NumericOffset_NumericOffsetComputing_TransactionRequired);
            if (string.IsNullOrEmpty(taskItem.Content))
            {
                return;
            }

            foreach(string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
            {
                DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
                // 先锁定目标行，再读取来源汇总并写回，保证重算与在线增量偏移串行化：
                // 在线偏移事务的 UPDATE 会等待目标行锁；重算提交后其 WHERE 旧值不匹配则整体回滚（含来源修改）。
                Entity targetEntity = runningContext.Service<IEntityService>().Get(targetDataKey.EntitySn);
                ICriteria lockCriteria = runningContext.Actuator<IDao>().CreateCriteria(targetEntity.Name)
                    .Add(VariableExpression.Eq(targetEntity.IdField.Name, targetDataKey.Id))
                    .SetLockOptions(new LockOptions(LockType.Update, LockConflictSolution.None));
                Edata targetData = lockCriteria.UniqueResult();
                if (targetData == null)
                {
                    continue;
                }
                NumericOffsetTarget numericOffsetTarget;
                if (runningContext.Service<IBentityComputingService>().TryGetTarget(targetData.EntityName, out numericOffsetTarget))
                {
                    numericOffsetTarget.Recompute(runningContext, targetData);
                    if (targetData.IsUpdated())
                    {
                        EdataModifyCommand.Execute(runningContext, targetData, numericOffsetTarget.GetCheckVersionFieldNames());
                    }
                }
            }
        }
    }
}
