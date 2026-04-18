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
using Ea.Data.Operational;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("c4f09303-1126-412c-b78e-14de717a50e5")] //0393f0c426112c41b78e14de717a50e5
    sealed class MultiBiciteBfieldMultiplePickerPopupTabsDynamicPresence : AbstractDynamicPresence<RequestedTabControl>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, RequestedTabControl root)
        {
            MultiBiciteBfieldMultiplePickerPopupResponderExtension extension = (MultiBiciteBfieldMultiplePickerPopupResponderExtension)parent.Responder.GetExtension(runningContext);

            foreach (EntityBiciteItem biciteItem in extension.Bfield.BiciteBfield.EntityBicite.Items)
            {
                QueryOperation queryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, biciteItem.TargetEntityName);
                if (queryOperation == null || ( !designing && !queryOperation.Check(runningContext, true)))
                {
                    continue;
                }

                root.Create(queryOperation.Bentity.DisplayName.Get(runningContext), CreateTabContent(runningContext, designing, queryOperation, root));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="queryOperation"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        private MultiBiciteBfieldMultiplePickerPopupTabContent CreateTabContent(IRunningContext runningContext, bool designing, QueryOperation queryOperation, RequestedTabControl root)
        {
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(queryOperation.EntityName);

            MultiBiciteBfieldMultiplePickerPopupTabContent tabContent = new MultiBiciteBfieldMultiplePickerPopupTabContent(queryOperation);

            new Table() { EnableRowChoice = true }
                .SetReferencingPresence(bentityAppearance.EnsurePopupTableKey(runningContext))
                .AppendTo(tabContent.Controls);

            new PaginationNav()
                .SetReferencingPresence(PaginationNav.EnsureSnippetPresenceKey(runningContext))
                .AppendTo(tabContent.Controls);

            return tabContent;
        }
    }
}
