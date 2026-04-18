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
using Ea.Globalization;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Field;
using Ea.Web.Mold;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("17e97803-0a50-4957-9c63-ed597e169f3e")] //0378e917500a57499c63ed597e169f3e
    sealed class ListForestDynamicPresence : AbstractDynamicPresence<Repeater>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, Repeater host)
        {
            ListResponderExtension extension = (ListResponderExtension)parent.Responder.GetExtension(runningContext);

            if (designing)
            {
                RepeaterItem repeaterItem = new RepeaterItem(-1);

                TreeView treeView = new TreeView() { TreeDataType = typeof(Tree<Edata>) };
                treeView.AppendTo(repeaterItem.Controls);

                host.Controls.Add(repeaterItem);
            }
            else
            {
                host.ItemGroupCreate += delegate (ControlCollection container, int groupIndex)
                {
                    RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
                    CreateTreeView(repeaterItem.Controls, extension.Bentity);
                    container.Add(repeaterItem);
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="bentity"></param>
        private void CreateTreeView(ControlCollection container, Bentity bentity)
        {
            TreeView treeView = new TreeView() { TreeDataType = typeof(Tree<Edata>) };
            treeView.ItemGroupCreate += delegate (ControlCollection c, int groupIndex)
            {
                TreeViewItem treeViewItem = new TreeViewItem(groupIndex);

                if (bentity.TokenBfield != null)
                {
                    BfieldText text = new BfieldText(bentity.EntityName, bentity.TokenBfield.Name);
                    treeViewItem.Controls.Add(text);
                }

                c.Add(treeViewItem);
            };
        }
    }
}
