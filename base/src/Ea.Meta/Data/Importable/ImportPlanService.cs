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

using Ea.Meta;
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ImportPlanService), typeof(IBentityService), typeof(IOperationService))]
    public sealed class ImportPlanService : AbstractPrimaryMetaModelService
    {
        private Dictionary<Comb, ImportPlan> dictionary;
        private Dictionary<Comb, List<ImportPlan>> operationMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ImportPlan Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<ImportPlan> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        /// <returns></returns>
        public ICollection<ImportPlan> GetAllByOperation(Comb operationId)
        {
            List<ImportPlan> plans;
            if (operationMap.TryGetValue(operationId, out plans))
            {
                return plans.AsReadOnly();
            }
            return new List<ImportPlan>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;

            Kernel kernel = runningContext.Kernel;

            dictionary = new Dictionary<Comb, ImportPlan>();
            operationMap = new Dictionary<Comb, List<ImportPlan>>();

            foreach (ImportPlan plan in MetaUtil.GetAllEvery<ImportPlan>(runningContext, ImportPlan.META_PATH, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)plan).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(plan, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(plan.Id, plan);
                CUtil.EnsureList<Comb, ImportPlan>(operationMap, plan.OperationId).Add(plan);
            }

            return result;
        }
    }
}