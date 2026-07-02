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
    /// 确保生成依存目标后台任务
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("5c1f7403-05ca-48b0-96d1-0f09a8f65fa0")] //03741f5cca05b04896d10f09a8f65fa0
    public sealed class DependentEnsureTargetBatchProcessing : EdataBatchProcessing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageSize"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static DependentEnsureTargetBatchProcessing Create(IRunningContext runningContext, int pageSize, string targetEntityName)
        {
            DependentTarget dependentTarget;
            if (!runningContext.Service<IBentityComputingService>().TryGetTarget(targetEntityName, out dependentTarget))
            {
                throw new NotSupportedException();
            }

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

            return CreateAndPrepare<DependentEnsureTargetBatchProcessing>(runningContext, pageSize, itemContentBuild, criterias.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BatchProcessingItem taskItem)
        {
            // 第一段是计算模型Id，之后是来源数据的Id
            string[] stringArray = taskItem.Content.Split(Formatter.COMMA_CHAR);
            DependentComputing computing = (DependentComputing)runningContext.Service<IBentityComputingService>().Get(Plain.DeserializeComb(stringArray[0]));
            runningContext.EnsureDataIsland();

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
        private void EnsureTargets(IRunningContext runningContext, DependentComputing computing, Edata source)
        {
            DependentComputingTrigger.EnsureExistingOrDeleting(runningContext, computing, source);
        }
    }
}
