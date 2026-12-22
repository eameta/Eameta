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

using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a6757703-79c7-425c-a24f-929a1e0d5c2e")] //037775a6c7795c42a24f929a1e0d5c2e
    public sealed class SiciteSinglePickerPopupTablePanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Table table;
            Controls.Add(table = new Table());
            table.Responsive = false;

            Bentity bentity = DataResource.MultiItems.Get<Edata>(String.Empty).GetSpec<Bentity>();
            BentityAppearance bentityAppearance = Service<IBentityAppearanceService>().Get(bentity.EntityName);

            SnippetPresenceKey presenceKey = bentityAppearance.EnsurePopupTableKey(RunningContext);
            Presence presence = presenceKey.Get(RunningContext);
            presence.Load(RunningContext, table);
        }
    }
}
