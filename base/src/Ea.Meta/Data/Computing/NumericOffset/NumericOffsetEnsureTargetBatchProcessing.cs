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
    /// 确保生成偏移目标后台任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("271e7403-8ac7-4af7-b81b-8f0e8ade9c7b")] //03741e27c78af74ab81b8f0e8ade9c7b
    public sealed class NumericOffsetEnsureTargetBatchProcessing : EdataBatchProcessing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static NumericOffsetEnsureTargetBatchProcessing Create(IRunningContext runningContext, int pageSize, string targetEntityName)
        {
            // 与 NumericOffsetRecomputeBatchProcessing 共享目标级数据库锁，避免确保目标与重算并发修改同一目标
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

                NumericOffsetTarget numericOffsetTarget;
                if (!runningContext.Service<IBentityComputingService>().TryGetTarget(targetEntityName, out numericOffsetTarget))
                {
                    throw new NotSupportedException();
                }

                List<ICriteria> criterias = new List<ICriteria>();
                Dictionary<ICriteria, NumericOffsetComputing> criteriaComputings = new Dictionary<ICriteria, NumericOffsetComputing>();
                foreach(NumericOffsetComputing computing in numericOffsetTarget.Computings)
                {
                    // 只有“自动添加”策略才允许代为生成缺失目标；
                    // “中断”策略下目标缺失应暴露错误，不能通过补齐任务静默创建目标。
                    if (computing.MissingTargetTreatment != NumericOffsetMissingTargetTreatment.New)
                    {
                        continue;
                    }
                    ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(computing.SourceEntityName);
                    criterias.Add(criteria);
                    criteriaComputings.Add(criteria, computing);
                }

                Func<ICriteria, IList<Edata>, string> itemContentBuild = delegate (ICriteria criteria, IList<Edata> dataList)
                {
                    NumericOffsetComputing computing = criteriaComputings[criteria];
                    List<string> results = new List<string>();
                    results.Add(Plain.Serialize(computing.Id));
                    foreach(Edata data in dataList)
                    {
                        results.Add(Plain.Serialize(data.Id));
                    }
                    return CUtil.Join(results, Formatter.COMMA);
                };

                return CreateAndPrepare<NumericOffsetEnsureTargetBatchProcessing>(runningContext, pageSize, itemContentBuild, criterias.ToArray());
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

            // 第一段是联动模型Id，之后是来源数据的Id
            string[] stringArray = taskItem.Content.Split(Formatter.COMMA_CHAR);
            NumericOffsetComputing computing = (NumericOffsetComputing)runningContext.Service<IBentityComputingService>().Get(Plain.DeserializeComb(stringArray[0]));

            for (int i = 1; i < stringArray.Length; i++)
            {
                Comb sourceDataId = Plain.DeserializeComb(stringArray[i]);
                Edata sourceData = Inquiry.Get(runningContext, computing.SourceEntityName, sourceDataId);
                EnsureTargets(runningContext, computing, sourceData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        private void EnsureTargets(IRunningContext runningContext, NumericOffsetComputing computing, Edata source)
        {
            // 再次校验目标缺失策略，避免非“自动添加”的联动模型被补齐任务创建目标
            if (computing.MissingTargetTreatment != NumericOffsetMissingTargetTreatment.New)
            {
                return;
            }

            if (!computing.EvaluateSourceCondition(runningContext, source))
            {
                return;
            }

            List<Edata> targets = computing.GetTargets(runningContext, source);
            if (targets.Count > 0)
            {
                return;
            }

            // 添加
            Edata target = computing.TargetBentity.CreateNew(runningContext, true);
            target.SetId(Comb.NewComb());
            computing.FillTarget(runningContext, source, target);
            EdataAddCommand.Execute(runningContext, target);
        }
    }
}
