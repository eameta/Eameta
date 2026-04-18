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