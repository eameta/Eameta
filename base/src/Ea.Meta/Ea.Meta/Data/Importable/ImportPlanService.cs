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