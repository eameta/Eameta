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
using System.Linq;
using System.Reflection;
using Ea.Meta;
using Ea.Operational;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityOperationSpecificationService), typeof(IOperationService))]
    sealed class BentityOperationSpecificationService : AbstractPrimaryMetaModelService, IBentityOperationSpecificationService
    {
        private static readonly IList<BentityOperation> EmptyOperations = new List<BentityOperation>().AsReadOnly();

        private Dictionary<string, BentityOperationSpecification> bentityDictionary;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<BentityOperationSpecification> Specifications
        {
            get { return bentityDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return bentityDictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentityOperationSpecification"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out BentityOperationSpecification bentityOperationSpecification)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return bentityDictionary.TryGetValue(entityName, out bentityOperationSpecification);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<BentityOperation> GetAll(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            BentityOperationSpecification bentityOperationSpecification;
            return bentityDictionary.TryGetValue(entityName, out bentityOperationSpecification)
                         ? bentityOperationSpecification.Operations
                         : EmptyOperations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            bentityDictionary = new Dictionary<string, BentityOperationSpecification>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, BentityOperationSpecification.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
            {
                BentityOperationSpecification bentityOperationSpecification = metaItem.Deserialize<BentityOperationSpecification>(kernel);
                bentityDictionary.Add(bentityOperationSpecification.EntityName, bentityOperationSpecification);
            }

            List<Operation> operations = runningContext.Service<IOperationService>().Operations
                .Where<Operation>(operation => operation is BentityOperation)
                .ToList<Operation>();
            // 排序是为了确保最初生成的操作成为默认操作
            operations.Sort((op1, op2) =>
            {
                int result = String.CompareOrdinal(((BentityOperation)op1).EntityName, ((BentityOperation)op2).EntityName);
                if (result != 0)
                {
                    return result;
                }
                return Comparer<Comb>.Default.Compare(op1.Id, op2.Id);
            });

            foreach (Operation operation in operations)
            {
                BentityOperation bentityOperation = operation as BentityOperation;
                if (bentityOperation == null)
                {
                    continue;
                }

                BentityOperationSpecification bentityOperationSpecification;
                if (!bentityDictionary.TryGetValue(bentityOperation.EntityName, out bentityOperationSpecification))
                {
                    bentityOperationSpecification = new BentityOperationSpecification(bentityOperation.EntityName);
                    bentityDictionary.Add(bentityOperation.EntityName, bentityOperationSpecification);
                }
                bentityOperationSpecification.RegisterOperation(bentityOperation);
            }

            foreach(BentityOperationSpecification bentityOperationSpecification in bentityDictionary.Values)
            {
                bentityOperationSpecification.InternalInitialize(runningContext);
            }
        }
    }
}
