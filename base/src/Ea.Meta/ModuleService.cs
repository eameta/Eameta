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

using Ea.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using static Ea.ValueRanging.BentityGetter;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IModuleService), typeof(IModuleGroupService))]
    sealed class ModuleService : AbstractPrimaryMetaModelService, IModuleService
    {
        private Dictionary<Comb, Module> dictionary;
        private IList<Module> list;
        private Dictionary<string, Module> shortKeys;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Module Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(String.Format("Not found Module by id \"{0}\".", id), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Module module)
        {
            return dictionary.TryGetValue(id, out module);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortKey"></param>
        /// <returns></returns>
        public Module GetByShortKey(string shortKey)
        {
            ArgumentNullException.ThrowIfNull(shortKey);
            try
            {
                return shortKeys[shortKey];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(String.Format("Not found Module by shortKey \"{0}\".", shortKey), ex);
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
        public ICollection<Module> Modules
        {
            get { return list; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return list;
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

            dictionary = new Dictionary<Comb, Module>();
            list = new List<Module>();
            shortKeys = new Dictionary<string, Module>();

            foreach(Module module in MetaUtil.GetAllEvery<Module>(runningContext, Module.META_PATH_ROOT, MetaSearchDepth.Children, true))
            {
                try
                {
                    ((IPrimaryMetaModel)module).Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(module, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(module.Id, module);
                list.Add(module);
                if (!string.IsNullOrEmpty(module.ShortKey))
                {
                    shortKeys.Add(module.ShortKey, module);
                }
            }

            ((List<Module>)list).Sort((module1, module2) =>
            {
                int result = Comparer<ModuleGroup>.Default.Compare(module1.Group, module2.Group);
                if (result != 0)
                {
                    return result;
                }

                return Comparer<Module>.Default.Compare(module1, module2);
            });
            list = ((List<Module>)list).AsReadOnly();

            return result;
        }
    }
}
