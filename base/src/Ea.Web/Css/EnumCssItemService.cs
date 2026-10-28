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

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IEnumCssItemService))]
    sealed class EnumCssItemService : AbstractPrimaryMetaModelService, IEnumCssItemService
    {
        private Dictionary<Comb, EnumCssItem> dictionary;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<EnumCssItem> Models
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out EnumCssItem metaModel)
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
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            dictionary = new Dictionary<Comb, EnumCssItem>();

            if (kernel.Status == KernelStatus.Fatal)
            {
                // 致命异常（如：主数据库无法连接时）不加载，尽量保持运行正常
                return;
            }

            foreach(MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, EnumCssItem.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                EnumCssItem metaModel = metaItem.Deserialize<EnumCssItem>(kernel);
                dictionary.Add(metaModel.Id, metaModel);
            }
        }
    }
}
