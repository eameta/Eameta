using System.Collections.Generic;
using Ea.Data.Interactive;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IInnercomputingService),
        typeof(IBentityIntercomputationService),
        typeof(IBfieldIntercomputationService),
        typeof(IBentityService))]
    sealed class InnercomputingService: AbstractService, IInnercomputingService
    {
        private readonly Dictionary<string, BentityInnercomputingBundle> dictionary = new Dictionary<string, BentityInnercomputingBundle>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bundle"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out BentityInnercomputingBundle bundle)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.TryGetValue(entityName, out bundle);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<BentityInnercomputingBundle> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            IDictionary<string, List<IInnercomputing>> intercomputationMap = new Dictionary<string, List<IInnercomputing>>();
            foreach(IInnercomputingProvider provider in runningContext.Kernel.Extension.CreateInstances<IInnercomputingProvider>())
            {
                foreach(IInnercomputing intercomputation in provider.GetAll(runningContext))
                {
                    CUtil.EnsureGet<string, List<IInnercomputing>>(intercomputationMap, intercomputation.EntityName).Add(intercomputation);
                }
            }

            foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                List<IInnercomputing> intercomputings;
                if (!intercomputationMap.TryGetValue(bentity.EntityName, out intercomputings))
                {
                    intercomputings = new List<IInnercomputing>();
                }
                dictionary.Add(bentity.EntityName, new BentityInnercomputingBundle(runningContext, bentity, intercomputings));
            }
        }
    }
}
