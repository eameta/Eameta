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

using Ea.Data;
using Ea.Data.Listening;
using Ea.Meta;
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityAppearanceService), typeof(IBentityService), typeof(IOperationService))]
    sealed class BentityAppearanceService : AbstractPrimaryMetaModelService, IBentityAppearanceService
    {
        private Dictionary<string, BentityAppearance> dictionary = new Dictionary<string, BentityAppearance>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public BentityAppearance Get(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary[entityName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="appearance"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out BentityAppearance appearance)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.TryGetValue(entityName, out appearance);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BentityAppearance> Appearances
        {
            get { return dictionary.Values; }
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
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;

            dictionary = new Dictionary<string, BentityAppearance>();
            foreach(BentityAppearance bentityApperance in MetaUtil.GetAllEvery<BentityAppearance>(runningContext, BentityAppearance.META_PATH, MetaSearchDepth.Children, false))
            {
                try
                {
                    bentityApperance.InternalInitialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(bentityApperance, "Fail to initialize BentityAppearance.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(bentityApperance.EntityName, bentityApperance);
            }

            // 
            foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                if (dictionary.ContainsKey(bentity.EntityName))
                {
                    continue;
                }

                BentityAppearance bentityAppearance = new BentityAppearance(bentity);
                bentityAppearance.InternalInitialize(runningContext);
                dictionary.Add(bentity.EntityName, bentityAppearance);
            }

            return result;
        }
    }
}
