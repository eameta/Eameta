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
using Ea.Meta;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityValidationService), typeof(IBentityService))]
    internal sealed class BentityValidationService : AbstractPrimaryMetaModelService, IBentityValidationService
    {
        private readonly ICollection<BentityValidation> emptyValidations = new List<BentityValidation>().AsReadOnly();

        private Dictionary<Comb, BentityValidation> idDictionary;
        private Dictionary<string, List<BentityValidation>> entityValidations;

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<BentityValidation> Validations
        {
            get { return idDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<BentityValidation> GetValidationsByEntity(string entityName)
        {
            List<BentityValidation> validations;
            if (entityValidations.TryGetValue(entityName, out validations))
            {
                return validations.AsReadOnly();
            }
            return emptyValidations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="validation"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out BentityValidation validation)
        {
            return idDictionary.TryGetValue(id, out validation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BentityValidation Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idDictionary.Values;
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
            idDictionary = new Dictionary<Comb, BentityValidation>();
            entityValidations = new Dictionary<string, List<BentityValidation>>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, BentityValidation.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                BentityValidation dataValidation = metaItem.Deserialize<BentityValidation>(kernel);
                try
                {
                    ((IPrimaryMetaModel)dataValidation).Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(dataValidation, "Fail to initialize BentityValidation.", ex);
                        continue;
                    }
                    throw;
                }

                idDictionary.Add(dataValidation.Id, dataValidation);

                List<BentityValidation> validations;
                if (!entityValidations.TryGetValue(dataValidation.EntityName, out validations))
                {
                    entityValidations.Add(dataValidation.EntityName, validations = new List<BentityValidation>());
                }
                validations.Add(dataValidation);
            }

            IComparer<BentityValidation> comparer = BentityValidation.CreateComparer(runningContext);
            foreach(List<BentityValidation> list in entityValidations.Values)
            {
                list.Sort(comparer);
            }

            return result;
        }

        #endregion
    }
}