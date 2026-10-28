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

using Ea.Authorization.Data;
using Ea.Data;
using Ea.Data.Grouping;
using Ea.Data.Operational;
using Ea.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IOperationService), typeof(IBentityService), typeof(IGroupByService), typeof(IDataRangeService), typeof(IPredefinedDataRangesService))]
    sealed class OperationService : AbstractPrimaryMetaModelService, IOperationService
    {
        private static readonly IList<Operation> emptyOperations = new List<Operation>().AsReadOnly();

        private Dictionary<Comb, Operation> operationDictionary;
        private Dictionary<Comb, List<Operation>> groupOpertionsMap;
        private Dictionary<Comb, List<Operation>> moduleOperationsMap;
        private List<Operation> sortedOperations;
        private Dictionary<string, Operation> shortKeys;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Operation Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            try
            {
                return operationDictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(String.Format("Not found operation by id: {0}.", Plain.Serialize(id)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        public T Get<T>(Comb id) where T: Operation
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);

            Operation operation = Get(id);
            try
            {
                return (T)operation;
            }
            catch (InvalidCastException ex)
            {
                throw new EaException(String.Format("Cannot case operation from {0} to {1}.", operation.GetType(), typeof(T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Operation operation)
        {
            return operationDictionary.TryGetValue(id, out operation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        public T GetByShortKey<T>(string shortKey) where T : Operation
        {
            ArgumentNullException.ThrowIfNull(shortKey);

            Operation operation = null;
            try
            {
                operation = shortKeys[shortKey];
                return (T)operation;
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(String.Format("Not found operation by shortKey: {0}.", shortKey), ex);
            }
            catch (InvalidCastException ex)
            {
                throw new EaException(String.Format("Cannot case operation from {0} to {1}.", operation?.GetType(), typeof(T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        public bool ContainsShortKey(string shortKey)
        {
            ArgumentNullException.ThrowIfNull(shortKey);
            return shortKeys.ContainsKey(shortKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IList<Operation> GetOperationsByGroup(Comb groupId)
        {
            List<Operation> operations;
            if (groupOpertionsMap.TryGetValue(groupId, out operations))
            {
                return operations.AsReadOnly();
            }
            return emptyOperations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public IList<Operation> GetOperationsByModule(Comb moduleId)
        {
            List<Operation> operations;
            if (moduleOperationsMap.TryGetValue(moduleId, out operations))
            {
                return operations.AsReadOnly();
            }
            return emptyOperations;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public ICollection<Operation> GetOperations(ref PagingInfo pagingInfo)
        {
            if (pagingInfo == null)
            {
                return sortedOperations;
            }
            return pagingInfo.GetItems(sortedOperations, ref pagingInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IEnumerable<T> GetOperations<T>() where T: Operation
        {
            foreach (Operation operation in sortedOperations)
            {
                if (operation is T typedOperation)
                {
                    yield return typedOperation;
                }
            }
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<Operation> Operations
        {
            get { return sortedOperations.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return sortedOperations.AsReadOnly();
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

            operationDictionary = new Dictionary<Comb, Operation>();
            groupOpertionsMap = new Dictionary<Comb, List<Operation>>();
            moduleOperationsMap = new Dictionary<Comb, List<Operation>>();
            shortKeys = new Dictionary<string, Operation>();

            foreach (Operation operation in MetaUtil.GetAllEvery<Operation>(runningContext, BentityOperation.META_PATH_ROOT, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)operation).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(operation, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                Add(operation);
            }

            foreach(IOperationProvider operationProvider in runningContext.Kernel.Extension.CreateInstances<IOperationProvider>())
            {
                foreach(Operation operation in operationProvider.GetAll(runningContext))
                {
                    Add(operation);
                }
            }

            // 后初始化
            foreach(Operation operation in operationDictionary.Values)
            {
                try
                {
                    operation.PostInitialize(runningContext, this);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(operation, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }
            }

            sortedOperations = new List<Operation>(operationDictionary.Values);
            sortedOperations.Sort(Operation.CreateComparison(runningContext));

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        private void Add(Operation operation)
        {
            operationDictionary.Add(operation.Id, operation);
            CUtil.EnsureList<Comb, Operation>(moduleOperationsMap, operation.Module.Id).Add(operation);

            if (operation.PurviewPoint != null)
            {
                CUtil.EnsureList<Comb, Operation>(groupOpertionsMap, operation.PurviewPoint.Id).Add(operation);
            }

            if (!string.IsNullOrEmpty(operation.ShortKey))
            {
                shortKeys.Add(operation.ShortKey, operation);
            }
        }
    }
}
