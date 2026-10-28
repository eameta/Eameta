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

using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Web.Nav;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 多区域MDI控制页，提供菜单导航和多标签管理
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [PageType(PageType.MdiController, FormType.None, DisableDesignEntry = true, PageStyle = PageStyle.None)]
    [ResponderExtension(typeof (MdriControllerResponderExtension), Category = ResponderCategory.Other)]
    [GuidAttribute("656c8303-e583-460a-9931-86c303e9a05a")] //03836c6583e50a46993186c303e9a05a
    public sealed class MdriController : AbstractMdiController<MdriControllerResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            MenuItemInstance mii = current.Get<MenuItemInstance>();
            current.SetMulti<MenuRegionInstance>(mii.Children);

            List<IMenuRender> renders = new List<IMenuRender>();
            foreach(MenuItemInstance child in mii.Children)
            {
                renders.Add(new MdiControllerMenuRender(ClientId, child.Item.Id));
            }
            current.SetMulti<IMenuRender>(renders);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<MenuRegionInstance>().AddMulti<IMenuRender>();
        }
    }
}