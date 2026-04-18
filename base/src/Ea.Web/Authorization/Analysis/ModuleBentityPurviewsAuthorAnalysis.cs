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

using Ea.Authorization;
using Ea.Authorization.Field;
using Ea.Data;
using Ea.Operational;
using Ea.Web.UI;
using System.Collections.Generic;

namespace Ea.Web.Authorization.Analysis
{
    /// <summary>
    /// 表字段范围
    /// </summary>
    internal sealed class ModuleBentityPurviewsAuthorAnalysis : Control
    {
        /// <summary>
        /// 
        /// </summary>
        public ModuleBentityPurviewsAuthorAnalysis()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
            HtmlDiv container = new HtmlDiv().AddCss("ea-authorize-bentity-purviews").AppendTo<HtmlDiv>(Controls);

            Repeater repeater = new Repeater();
            repeater.ItemGroupCreate += ItemGroupCreate;
            container.Controls.Add(repeater);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Module module = current.Get<Module>();

            List<Bentity> bentities = CUtil.Filter<Bentity>(Service<IBentityService>().GetAllByModule(module.Id),
                delegate (Bentity bentity) { return bentity.RightFieldCount > 0; });
            bentities.Sort(Bentity.CreateDesigningDisplayNameComparer<Bentity>(RunningContext));
            current.SetMulti<Bentity>(string.Empty, bentities);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<Bentity>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Visible = DataContext.CountMulti() > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
            container.Add(repeaterItem);
            repeaterItem.Controls.Add(new ModuleBentityPurviewAuthorAnalysis());
        }
    }
}