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
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authorization.Analysis
{
    /// <summary>
    /// 表范围
    /// </summary>
    public class ModuleBentityPurviewAuthorAnalysis : Control
    {
        /// <summary>
        /// 
        /// </summary>
        public ModuleBentityPurviewAuthorAnalysis()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            Controls.Add(fieldset);
            fieldset.AddCss("ea-authorize-bentity");
            fieldset.AddTitle(HtmlText.DisplayName<Bentity>(String.Empty));

            Repeater repeater = new Repeater();
            repeater.ItemGroupCreate += ItemGroupCreate;
            fieldset.Body.Add(repeater);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity bentity = current.Get<Bentity>();

            List<Bfield> bfields = CUtil.Filter<Bfield>(bentity.Fields, delegate (Bfield bfield) { return bfield.IsIndependentRight(); });
            current.SetMulti<Bfield>(string.Empty, bfields);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<Bfield>();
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
            repeaterItem.Controls.Add(new ModuleBfieldPurviewAuthorAnalysis());
        }
    }
}