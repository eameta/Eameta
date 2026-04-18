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
using Ea.Data;
using Ea.Web.Nav;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AuthorizePurviewPointsPanel : Control
    {
        /// <summary>
        /// 
        /// </summary>
        public AuthorizePurviewPointsPanel()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
            UlTreeView treeView = new UlTreeView();
            treeView.AddCss(UlTreeViewCssName.Normal);
            treeView.Toggleable = false;
            treeView.IgnoreRoot = true;
            treeView.TreeDataType = typeof(PurviewPoint);
            treeView.ItemGroupCreate += ItemGroupCreate;
            Controls.Add(treeView);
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
            current.Set(Service<IPurviewPointService>().GetTreeByModule(module.Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<PurviewPoint>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            TreeViewItem repeaterItem = new TreeViewItem(groupIndex);
            container.Add(repeaterItem);
            repeaterItem.Controls.Add(new AuthorizePurviewPointPanel());
        }
    }
}