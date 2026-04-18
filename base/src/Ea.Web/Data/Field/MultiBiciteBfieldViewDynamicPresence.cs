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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.Globalization;
using Ea.Web.Data.File;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("d4f69303-1ab6-4271-b8f2-7adf5264cbe0")] //0393f6d4b61a7142b8f27adf5264cbe0
    sealed class MultiBiciteBfieldViewDynamicPresence : AbstractDynamicPresence<MultiBiciteBfieldView>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MultiBiciteBfieldView root)
        {
            MultiBiciteBfield bfield = runningContext.Service<IBentityService>().Get(root.EntityName).Get(root.BfieldName).As<MultiBiciteBfield>();

            root.AddCss(MultiPickerControlCssName.View);
            Repeater ul = new Repeater();

            if (designing)
            {
                RepeaterItem li = new RepeaterItem().AppendTo<RepeaterItem>(ul.Controls);
                LoadList(runningContext, bfield, li.Controls);
            }
            else
            {
                ul.ItemGroupCreate += delegate (ControlCollection container, int groupIndex)
                {
                    RepeaterItem li = new RepeaterItem(groupIndex).AppendTo<RepeaterItem>(container);
                    LoadList(runningContext, bfield, li.Controls);
                };
            }

            ul.AppendTo(root.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="multiBiciteBfield"></param>
        /// <param name="bentityFileSpecification"></param>
        /// <param name="container"></param>
        private void LoadList(IRunningContext runningContext, MultiBiciteBfield multiBiciteBfield, ControlCollection container)
        {
            BfieldText fileNameView = new BfieldText();
            fileNameView.EntityName = multiBiciteBfield.BiciteBfield.Parent.EntityName;
            fileNameView.BfieldName = multiBiciteBfield.BiciteBfield.Name;
            container.Add(Control.Create<HtmlSpan>(fileNameView).AddCss("item"));
        }
    }
}
