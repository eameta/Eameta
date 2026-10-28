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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Redundant;
using Ea.Meta;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IMetaParameterService), typeof(IModuleService))]
    sealed class MetaParameterService : AbstractPrimaryMetaModelService, IMetaParameterService
    {
        private Dictionary<Comb, AbstractMetaParameter> dictionary;
        private List<AbstractMetaParameter> sortedList;
        private List<AbstractMetaParameter> nouserList;
        private List<AbstractMetaParameter> userList;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AbstractMetaParameter Get(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new KeyNotFoundException($"Not found MetaParameter by id \"{id}\".", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out AbstractMetaParameter parameter)
        {
            return dictionary.TryGetValue(id, out parameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public List<AbstractMetaParameter> GetAll(Comb moduleId)
        {
            return CUtil.Filter(dictionary.Values, delegate(AbstractMetaParameter parameter) { return parameter.Module.Id == moduleId; });
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="isUser"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public ICollection<AbstractMetaParameter> GetParameters(bool? isUser, ref PagingInfo pagingInfo)
        {
            List<AbstractMetaParameter> all;
            if (isUser.HasValue)
            {
                if (isUser.Value)
                {
                    all = userList;
                }
                else
                {
                    all = nouserList;
                }
            }
            else
            {
                all = sortedList;
            }

            if (pagingInfo == null)
            {
                return all.AsReadOnly();
            }
            return pagingInfo.GetItems(all, ref pagingInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<AbstractMetaParameter> Parameters
        {
            get { return sortedList.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<AbstractMetaParameter> NouserParameters
        {
            get => nouserList.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<AbstractMetaParameter> UserParameters
        {
            get => userList.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return sortedList.AsReadOnly();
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
            dictionary = new Dictionary<Comb, AbstractMetaParameter>();
            sortedList = new List<AbstractMetaParameter>();
            nouserList = new List<AbstractMetaParameter>();
            userList = new List<AbstractMetaParameter>();

            if (runningContext.Kernel.Status == KernelStatus.Fatal)
            {
                // 内核发生致命异常（如：数据库异常时）跳过元数据读取，让系统保持可访问状态
                return result;
            }

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, AbstractMetaParameter.META_PATH, MetaSearchDepth.Children, true, false))
            {
                AbstractMetaParameter parameter = metaItem.Deserialize<AbstractMetaParameter>(kernel);
                try
                {
                    ((IPrimaryMetaModel)parameter).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(parameter, ex);
                    }
                    else
                    {
                        throw;
                    }
                }

                dictionary.Add(parameter.Id, parameter);
                if (parameter.IsUser)
                {
                    userList.Add(parameter);
                }
                else
                {
                    nouserList.Add(parameter);
                }
                sortedList.Add(parameter);
            }

            sortedList.Sort(AbstractMetaParameter.CreateComparison(runningContext));
            nouserList.Sort(AbstractMetaParameter.CreateComparison(runningContext));
            userList.Sort(AbstractMetaParameter.CreateComparison(runningContext));

            return result;
        }
    }
}
