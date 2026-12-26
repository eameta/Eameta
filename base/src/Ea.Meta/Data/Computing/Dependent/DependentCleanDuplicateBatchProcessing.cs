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
using System.Runtime.InteropServices;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 清理依存目标重复数据后台任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8c7e4a03-6f2d-4b91-9d3a-5e2c1a7b4d90")] //038b7e8c2d6f914b9d3a5e2c1a7b4d90
    public sealed class DependentCleanDuplicateBatchProcessing : EdataBatchProcessing
    {
        private const string COMMENT_PREFIX = "CleanDuplicate:";

        /// <summary>
        /// 创建并准备清理重复目标任务
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static DependentCleanDuplicateBatchProcessing Create(IRunningContext runningContext, int pageSize, string targetEntityName)
        {
            using (IDatabaseLockHandle lockHandle = DatabaseLockService.Default.TryAcquire(
                runningContext,
                CreateLockResourceName(targetEntityName),
                TimeSpan.FromSeconds(10)))
            {
                if (lockHandle == null)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentCleanDuplicateBatchProcessing_TaskRunning, targetEntityName));
                }

                DependentTarget dependentTarget;
                if (!runningContext.Service<IBentityComputingService>().TryGetTarget(targetEntityName, out dependentTarget))
                {
                    throw new NotSupportedException();
                }

                EnsureNoRunningTask(runningContext, targetEntityName);

                List<ICriteria> criterias = new List<ICriteria>();
                Dictionary<ICriteria, DependentComputing> criteriaComputings = new Dictionary<ICriteria, DependentComputing>();
                foreach (DependentComputing computing in dependentTarget.Computings)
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
                    foreach (Edata data in dataList)
                    {
                        results.Add(Plain.Serialize(data.Id));
                    }
                    return CUtil.Join(results, Formatter.COMMA);
                };

                string comment = COMMENT_PREFIX + targetEntityName;
                DependentCleanDuplicateBatchProcessing task = EdataBatchProcessing.Create<DependentCleanDuplicateBatchProcessing>(runningContext, delegate (DependentCleanDuplicateBatchProcessing created)
                {
                    created.Comment = comment;
                    // 准备完成前 ItemTotal=0 会被 EnsureNoRunningTask 判为非活跃；创建时先占位为 1，Prepare 后写入实际总数
                    created.RunInfo.ItemTotal = 1;
                    // 单条清理失败不终止整批任务，失败项记入批次项错误与失败计数，便于页面查看进度和结果
                    created.RunInfo.IgnoreItemError = true;
                });
                try
                {
                    return (DependentCleanDuplicateBatchProcessing)Prepare(runningContext, task.Id, pageSize, itemContentBuild, criterias.ToArray());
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

        /// <summary>
        /// 构造清理重复任务锁资源名
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        private static string CreateLockResourceName(string targetEntityName)
        {
            return "DependentCleanDuplicateBatchProcessing:" + (targetEntityName ?? String.Empty);
        }

        /// <summary>
        /// 检查目标表是否已有未完成的清理重复任务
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
                throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentCleanDuplicateBatchProcessing_TaskRunning, targetEntityName));
            }
        }

        /// <summary>
        /// 处理一批来源数据的重复目标清理
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            if (String.IsNullOrEmpty(taskItem.Content))
            {
                return;
            }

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
                    continue;
                }
                computing.CleanupDuplicateTargets(runningContext, sourceData);
            }
        }
    }
}
