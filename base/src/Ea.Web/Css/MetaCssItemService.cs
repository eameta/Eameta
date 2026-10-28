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
using System.Globalization;
using Ea.Data;
using Ea.Meta;
using Ea.Web.Properties;

namespace Ea.Web.Css
{
    /// <summary>
    /// 元数据型样式服务（用于控件样式）
    /// </summary>
    [Service(typeof(IMetaCssItemService))]
    sealed class MetaCssItemService : AbstractPrimaryMetaModelService, IMetaCssItemService
    {
        private Dictionary<Comb, MetaCssItem> dictionary;
        private Dictionary<Comb, IList<MetaCssItem>> controlCssItems = new Dictionary<Comb, IList<MetaCssItem>>();
        private string hash;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MetaCssItem Get(Comb id)
        {
            try
            {
                return dictionary[id];
            }
            catch(KeyNotFoundException ex)
            {
                throw new CssException(string.Format(Resources.Ex_Ea_Web_Css_MetaCssItemService_NotFoundById, id), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cssItem"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out MetaCssItem cssItem)
        {
            return dictionary.TryGetValue(id, out cssItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<MetaCssItem> Items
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
        /// 获取指定控件对应的样式项（已按设计提示信息排序）
        /// </summary>
        /// <param name="controlTypeId"></param>
        /// <returns></returns>
        public IList<MetaCssItem> GetAll(Comb controlTypeId)
        {
            IList<MetaCssItem> cssItems;
            return controlCssItems.TryGetValue(controlTypeId, out cssItems) ? cssItems : new List<MetaCssItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsEmpty
        {
            get { return dictionary.Count == 0; }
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
            dictionary = new Dictionary<Comb, MetaCssItem>();
            Dictionary<Comb, List<MetaCssItem>> controlMetaItemList = new Dictionary<Comb, List<MetaCssItem>>();

            if (kernel.Status == KernelStatus.Fatal)
            {
                // 致命异常（如：主数据库无法连接时）不加载，尽量保持运行正常
                hash = string.Empty;
            }
            else
            {
                uint index = 0;
                foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, MetaCssItem.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
                {
                    try
                    {
                        MetaCssItem cssItem = metaItem.Deserialize<MetaCssItem>(kernel);
                        // 样式名称有固定的前缀
                        cssItem.Name = string.Concat(MetaCssItem.NAME_PREFIX, ZBase32Encoder.FromUInt(index++));
                        dictionary.Add(cssItem.Id, cssItem);

                        // 以控件类型标识来存储同类的所有样式项
                        CUtil.EnsureList<Comb, MetaCssItem>(controlMetaItemList, cssItem.ControlTypeId).Add(cssItem);
                    }
                    catch (Exception ex)
                    {
                        if (kernel.SkipMetaError)
                        {
                            result = ex.Message;
                            Logger.Error(String.Format("MetaItem {0} fail to create MetaCssItem.", metaItem.Path), ex);
                            continue;
                        }
                        throw;
                    }
                }

                hash = MetaUtil.GetAllEveryHash(runningContext, MetaCssItem.META_PATH_ROOT);
            }

            controlCssItems = new Dictionary<Comb, IList<MetaCssItem>>();
            foreach(KeyValuePair<Comb, List<MetaCssItem>> pair in controlMetaItemList)
            {
                pair.Value.Sort(delegate(MetaCssItem item1, MetaCssItem item2) { return string.Compare(item1.DesignPrompt, item2.DesignPrompt, true, CultureInfo.CurrentCulture); });
                controlCssItems.Add(pair.Key, pair.Value.AsReadOnly());
            }

            return result;
        }
    }
}
