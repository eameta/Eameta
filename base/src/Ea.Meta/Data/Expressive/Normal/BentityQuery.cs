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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Normal
{
    /// <summary>
    /// 表查询
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ddde8003-8c2d-472b-813e-fd629ff6ce19")] //0380dedd2d8c2b47813efd629ff6ce19
    public sealed class BentityQuery: PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = "Data" + MetaUtil.PATH_SEPARATOR + "Expressive" + MetaUtil.PATH_SEPARATOR + "Normal";

        QueryItemCollection items;
        IList<QueryItem> shortcutItems;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public QueryItemCollection Items
        {
            get => items ??= new QueryItemCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IList<QueryItem> ShortcutItems
        {
            get => shortcutItems;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Bentity = runningContext.Service<IBentityService>().Get(EntityName);

            // 对比字段上的属性
            foreach(AbstractNativeBfield bfield in Bentity.GetFields<AbstractNativeBfield>())
            {
                if (bfield.IsSupportQuery)
                {
                    // 确保新增
                    QueryItemBfield queryItem;
                    if (!Items.TryGet(bfield.Id, out queryItem))
                    {
                        Items.Add(queryItem = new QueryItemBfield(bfield));
                    }
                }
                else
                {
                    // 确保删除
                    if (Items.Contains(bfield.Id))
                    {
                        Items.Remove(bfield.Id);
                    }
                }
            }

            foreach (QueryItem queryItem in Items)
            {
                queryItem.InternalInitialize(runningContext);
            }

            // 处理快捷查询，提高速度
            shortcutItems = new List<QueryItem>();
            foreach (QueryItem queryItem in Items)
            {
                if (queryItem.IsShortcut)
                {
                    shortcutItems.Add(queryItem);
                }
            }
            // 至少确保有一个
            if (shortcutItems.Count == 0 && Items.Count > 0)
            {
                shortcutItems.Add(Items.First());
            }
            shortcutItems = ((List<QueryItem>)shortcutItems).AsReadOnly();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Formatter.String(runningContext.Kernel, UsualTextTemplate.Dot0_1, GetType(), Bentity.DisplayName.Get(runningContext));
        }
    }
}
