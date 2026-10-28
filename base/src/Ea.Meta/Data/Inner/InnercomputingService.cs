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
