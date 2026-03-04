using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Web.Nav;
using Ea.Web.Responsive;
using Ea.Web.Script;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 复杂MDI控制页，提供菜单导航和多标签管理
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [PageType(PageType.MdiController, FormType.None, DisableDesignEntry = true, PageStyle = PageStyle.None)]
    [ResponderExtension(typeof (MdiControllerResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("09d77403-1c36-4f1f-9e67-7deb6867828c")] //0374d709361c1f4f9e677deb6867828c
    public sealed class MdiController : AbstractMdiController<MdiControllerResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            MenuRegionInstance mri = (MenuRegionInstance)current.Get<MenuItemInstance>();
            current.Set<MenuRegionInstance>(mri);
            current.Set<IMenuRender>(new MdiControllerMenuRender(ClientId, mri.Item.Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<MenuRegionInstance>().Add<IMenuRender>();
        }
    }
}