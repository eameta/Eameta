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
using Ea.Data.Computing.Dependent;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 确保生成依存目标后台任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("5c1f7403-05ca-48b0-96d1-0f09a8f65fa0")] //03741f5cca05b04896d10f09a8f65fa0
    public sealed class DependentEnsureTargetBatchProcessing : EdataBatchProcessing
    {
        private static readonly object CreateLock = new object();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static DependentEnsureTargetBatchProcessing Create(IRunningContext runningContext, int pageSize, string targetEntityName)
        {
            using (IDatabaseLockHandle lockHandle = DatabaseLockService.Default.TryAcquire(
                runningContext,
                CreateLockResourceName(targetEntityName),
                TimeSpan.FromSeconds(10)))
            {
                if (lockHandle == null)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentEnsureTargetBatchProcessing_TaskRunning, targetEntityName));
                }

                lock (CreateLock)
                {
                    return CreateInternal(runningContext, pageSize, targetEntityName);
                }
            }
        }

        /// <summary>
        /// 构造批量补齐任务的数据库锁资源名，按目标表区分
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        private static string CreateLockResourceName(string targetEntityName)
        {
            return "DependentEnsureTargetBatchProcessing:" + (targetEntityName ?? String.Empty);
        }

        /// <summary>
        /// 在进程间互斥保护下创建并准备补齐任务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        private static DependentEnsureTargetBatchProcessing CreateInternal(IRunningContext runningContext, int pageSize, string targetEntityName)
        {
            DependentTarget dependentTarget;
            if (!runningContext.Service<IBentityComputingService>().TryGetTarget(targetEntityName, out dependentTarget))
            {
                throw new NotSupportedException();
            }

            EnsureNoRunningTask(runningContext, targetEntityName);

            List<ICriteria> criterias = new List<ICriteria>();
            Dictionary<ICriteria, DependentComputing> criteriaComputings = new Dictionary<ICriteria, DependentComputing>();
            foreach(DependentComputing computing in dependentTarget.Computings)
            {
                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(computing.SourceEntityName);
                criterias.Add(criteria);
                criteriaComputings.Add(criteria, computing);
            }

            Func<ICriteria, IList<Edata>, string> itemContentBuild = delegate (ICriteria criteria, IList<Edata> dataList)
            {
                DependentComputing computing = criteriaComputings[criteria];
                List<string> results = new List<string>();
                results.Add(Plain.Serialize(computing.Id));
                foreach(Edata data in dataList)
                {
                    results.Add(Plain.Serialize(data.Id));
                }
                return CUtil.Join(results, Formatter.COMMA);
            };

            DependentEnsureTargetBatchProcessing task = EdataBatchProcessing.Create<DependentEnsureTargetBatchProcessing>(runningContext, delegate(DependentEnsureTargetBatchProcessing created)
            {
                created.Comment = targetEntityName;
                // 准备完成前 ItemTotal=0 会被 EnsureNoRunningTask 判为非活跃；创建时先占位为 1，Prepare 后再写入实际总数
                created.RunInfo.ItemTotal = 1;
            });
            try
            {
                return (DependentEnsureTargetBatchProcessing)Prepare(runningContext, task.Id, pageSize, itemContentBuild, criterias.ToArray());
            }
            catch (Exception ex)
            {
                try
                {
                    task.RunInfo.IsError = true;
                    task.RunInfo.ErrorMsg = ex.Message;
                    CurrentContextSave(task, runningContext);
                }
                catch
                {
                    // 清理失败不覆盖 Prepare 的原始异常
                }
                throw;
            }
        }

        /// <summary>
        /// 保存创建失败的任务状态，避免其一直占用活跃任务占位
        /// </summary>
        /// <param name="task"></param>
        /// <param name="runningContext"></param>
        private static void CurrentContextSave(DependentEnsureTargetBatchProcessing task, IRunningContext runningContext)
        {
            task.Save(runningContext);
        }

        /// <summary>
        /// 检查目标表是否已有未完成的依存目标补齐任务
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
                .Add(VariableExpression.Eq(spec.CommentBfield.EntityFieldName, targetEntityName))
                .Add(VariableExpression.Eq(spec.IsErrorBfield.EntityFieldName, false))
                .Add(activeCondition, true)
                .List();
            if (runningTasks.Count > 0)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentEnsureTargetBatchProcessing_TaskRunning, targetEntityName));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            if (String.IsNullOrEmpty(taskItem.Content))
            {
                return;
            }

            // 第一段是联动模型Id，之后是来源数据的Id
            string[] stringArray = taskItem.Content.Split(Formatter.COMMA_CHAR);
            if (stringArray.Length == 0 || String.IsNullOrEmpty(stringArray[0]))
            {
                return;
            }

            BentityComputing baseComputing;
            if (!runningContext.Service<IBentityComputingService>().TryGet(Plain.DeserializeComb(stringArray[0]), out baseComputing))
            {
                return;
            }
            DependentComputing computing = baseComputing as DependentComputing;
            if (computing == null)
            {
                return;
            }
            runningContext.EnsureDataIsland();

            for (int i = 1; i < stringArray.Length; i++)
            {
                if (String.IsNullOrEmpty(stringArray[i]))
                {
                    continue;
                }

                Comb sourceDataId = Plain.DeserializeComb(stringArray[i]);
                Edata sourceData;
                if (!Inquiry.TryGet(runningContext, computing.SourceEntityName, sourceDataId, out sourceData))
                {
                    // 来源数据在任务创建后已被删除，跳过
                    continue;
                }
                EnsureTargets(runningContext, computing, sourceData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        private void EnsureTargets(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            DependentComputingTrigger.EnsureExistingOrDeleting(runningContext, computing, source);
        }
    }
}
