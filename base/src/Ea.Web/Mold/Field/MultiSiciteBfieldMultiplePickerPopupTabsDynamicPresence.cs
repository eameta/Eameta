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
using Ea.Authentication;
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
    [GuidAttribute("d6f59303-96e8-4b63-a30d-418615c59e24")] //0393f5d6e896634ba30d418615c59e24
    sealed class MultiSiciteBfieldMultiplePickerPopupTabsDynamicPresence : AbstractDynamicPresence<RequestedTabControl>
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
            MultiSiciteBfieldMultiplePickerPopupResponderExtension extension = (MultiSiciteBfieldMultiplePickerPopupResponderExtension)parent.Responder.GetExtension(runningContext);

            QueryOperation queryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, extension.Bfield.SiciteBfield.TargetBentity.EntityName);
            if (queryOperation == null || (!designing && !queryOperation.Check(runningContext, true)))
            {
                return;
            }

            root.Create(queryOperation.Bentity.DisplayName.Get(runningContext), CreateTabContent(runningContext, designing, queryOperation, root));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="queryOperation"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        private MultiSiciteBfieldMultiplePickerPopupTabContent CreateTabContent(IRunningContext runningContext, bool designing, QueryOperation queryOperation, RequestedTabControl root)
        {
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(queryOperation.EntityName);

            MultiSiciteBfieldMultiplePickerPopupTabContent tabContent = new MultiSiciteBfieldMultiplePickerPopupTabContent(queryOperation);

            Table grid = new Table();
            tabContent.Controls.Add(grid);

            bentityAppearance.DefaultTable.LoadMultiplePicker(runningContext, designing, grid);

            tabContent.Controls.Add(Pagination.CreateTableBottom(10));

            return tabContent;
        }
    }
}
