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