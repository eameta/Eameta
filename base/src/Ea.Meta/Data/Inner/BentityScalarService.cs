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

using Ea.Data.Inner;
using Ea.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityScalarService), typeof(IBentityService))]
    sealed class BentityScalarService : AbstractPrimaryMetaModelService, IBentityScalarService
    {
        static readonly IList<BentityScalar> EmptyBentityScalars = new List<BentityScalar>().AsReadOnly();

        private Dictionary<Comb, BentityScalar> dictionary;
        private Dictionary<string, List<BentityScalar>> entityNameDict;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BentityScalar Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);

            try
            {
                return dictionary[id];
            }
            catch(Exception ex)
            {
                throw new EaException($"Cannot find {nameof(BentityScalar)} by {id}.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<BentityScalar> GetAll(string entityName)
        {
            if (entityNameDict.TryGetValue(entityName, out List<BentityScalar> list))
            {
                return list.AsReadOnly();
            }
            return EmptyBentityScalars;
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

            // 配置重新加载：旧的缓存值全部作废，并唤醒所有等待中的订阅者
            BentityScalarCacheService.Instance.Clear();

            dictionary = new Dictionary<Comb, BentityScalar>();
            entityNameDict = new Dictionary<string, List<BentityScalar>>();

            foreach (BentityScalar bentityScalar in MetaUtil.GetAllEvery<BentityScalar>(runningContext, BentityScalar.META_PATH_ROOT, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)bentityScalar).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(bentityScalar, ex);
                    }
                    else
                    {
                        throw;
                    }
                }

                dictionary.Add(bentityScalar.Id, bentityScalar);
                CUtil.EnsureList<string, BentityScalar>(entityNameDict, bentityScalar.EntityName).Add(bentityScalar);
            }

            // 排序
            foreach(List<BentityScalar> list in entityNameDict.Values)
            {
                list.Sort((item1, item2) =>
                {
                    int result = string.CompareOrdinal(item1.ModelComment, item2.ModelComment);
                    if (result != 0)
                    {
                        return result;
                    }
                    return Comparer<Comb>.Default.Compare(item1.Id, item2.Id);
                });
            }

            return result;
        }
    }
}
