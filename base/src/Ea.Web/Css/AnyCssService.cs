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
using Ea.Web.Responsive;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IAnyCssService))]
    sealed class AnyCssService : AbstractPrimaryMetaModelService, IAnyCssService
    {
        private Dictionary<Comb, AnyCss> dictionary;

        private ConcurrentDictionary<Comb, List<AnyCss>> moduleCache;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<AnyCss> All
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AnyCss Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out AnyCss metaModel)
        {
            return dictionary.TryGetValue(id, out metaModel);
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
        /// <param name="responderExtension"></param>
        /// <returns></returns>
        public IEnumerable<AnyCss> GetCsses(ResponderExtension responderExtension)
        {
            ArgumentValidation.CheckNull(nameof(responderExtension), responderExtension);
            IEnumerable<AnyCss> moduleCsses = GetModuleCsses(responderExtension.Module);
            return moduleCsses;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        private IEnumerable<AnyCss> GetModuleCsses(Module module)
        {
            List<AnyCss> results = moduleCache.GetOrAdd(module.Id, CreateModuleCsses);
            return results.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        private List<AnyCss> CreateModuleCsses(Comb moduleId)
        {
            var results = new List<AnyCss>();
            foreach (AnyCss anyCss in dictionary.Values)
            {
                if (anyCss.ModuleIds != null && anyCss.ModuleIds.Contains(moduleId))
                {
                    results.Add(anyCss);
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            dictionary = new Dictionary<Comb, AnyCss>();
            moduleCache = new ConcurrentDictionary<Comb, List<AnyCss>>();

            Kernel kernel = runningContext.Kernel;

            if (kernel.Status == KernelStatus.Fatal)
            {
                // 致命异常（如：主数据库无法连接时）不加载，尽量保持运行正常
                return;
            }

            foreach(MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, AnyCss.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                try
                {
                    AnyCss metaModel = metaItem.Deserialize<AnyCss>(kernel);
                    ((IPrimaryMetaModel)metaModel).Initialize(runningContext);
                    dictionary.Add(metaModel.Id, metaModel);
                }
                catch (Exception ex)
                {
                    // 屏蔽错误，确保基本功能运行正常
                    Logger.Error($"元数据：{metaItem.Path}发生异常。", ex);
                }
            }
        }
    }
}
