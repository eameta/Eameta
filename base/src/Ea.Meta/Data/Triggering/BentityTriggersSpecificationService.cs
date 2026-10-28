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

using System;
using System.Collections;
using System.Collections.Generic;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Meta;
using Ea.Properties;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof (IBentityTriggersSpecificationService), typeof(IBentityService), typeof(IDataTriggerService))]
    internal sealed class BentityTriggersSpecificationService : AbstractPrimaryMetaModelService, IBentityTriggersSpecificationService
    {
        private Dictionary<Comb, IDataTrigger> idDictionary;
        private Dictionary<string, BentityTriggersSpecification> bentityListenings;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BentityTriggersSpecification> ListeningSpecifications
        {
            get { return bentityListenings.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public BentityTriggersSpecification GetListeningSpecification(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            BentityTriggersSpecification bentityTriggersSpecification;
            if (bentityListenings.TryGetValue(entityName, out bentityTriggersSpecification))
            {
                return bentityTriggersSpecification;
            }
            throw new KeyNotFoundException(Formatter.String(Resources.Ex_Ea_Meta_Listening_DataTriggerService_NotFoundListeningByEntityName, entityName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentityTriggersSpecification"></param>
        /// <returns></returns>
        public bool TryGetListeningSpecification(string entityName, out BentityTriggersSpecification bentityTriggersSpecification)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return bentityListenings.TryGetValue(entityName, out bentityTriggersSpecification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return bentityListenings.Values;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;
            idDictionary = new Dictionary<Comb, IDataTrigger>();
            bentityListenings = new Dictionary<string, BentityTriggersSpecification>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, BentityTriggersSpecification.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                BentityTriggersSpecification bentityTriggersSpecification = metaItem.Deserialize<BentityTriggersSpecification>(kernel);
                try
                {
                    ((IPrimaryMetaModel)bentityTriggersSpecification).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(bentityTriggersSpecification, ex);
                    }
                    else
                    {
                        throw;
                    }
                }
                bentityListenings.Add(bentityTriggersSpecification.EntityName, bentityTriggersSpecification);
            }

            // 补上侦听器
            foreach(Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                if (!bentity.Entity.HasIdField || !bentity.Entity.Writable)
                {
                    continue;
                }
                if (bentityListenings.ContainsKey(bentity.EntityName))
                {
                    continue;
                }

                BentityTriggersSpecification bentityTriggersSpecification = new BentityTriggersSpecification();
                bentityTriggersSpecification.EntityName = bentity.EntityName;
                bentityListenings.Add(bentityTriggersSpecification.EntityName, bentityTriggersSpecification);
            }

            // 排序并初始化
            // 排序是为了确保触发器的执行顺序固定
            foreach(BentityTriggersSpecification triggerSpecfication in bentityListenings.Values)
            {
                ((IPrimaryMetaModel)triggerSpecfication).Initialize(runningContext);
            }

            return result;
        }

        #endregion
    }
}