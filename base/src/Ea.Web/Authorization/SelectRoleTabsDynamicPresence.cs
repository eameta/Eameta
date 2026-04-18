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
using System.Security.Cryptography;
using System.Text;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("f0d67403-b71a-4359-88c8-edd434f02f19")] //0374d6f01ab7594388c8edd434f02f19
    sealed class SelectRoleTabsDynamicPresence : AbstractDynamicPresence<RequestedTabControl>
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
            List<Bentity> bentities = new();
            foreach (string roleEntityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(RoleEntityTag.NAME))
            {
                bentities.Add(runningContext.Service<IBentityService>().Get(roleEntityName));
            }
            bentities.Sort(PrimaryMetaModel.CreateComparison<Bentity>(runningContext));

            foreach (Bentity roleMemberBentity in bentities)
            {
                AddTabPage(runningContext, designing, root, roleMemberBentity);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="root"></param>
        /// <param name="bentity"></param>
        private void AddTabPage(IRunningContext runningContext, bool designing, RequestedTabControl root, Bentity bentity)
        {
            root.Create(bentity.DisplayName.Get(runningContext), CreateTabContent(runningContext, designing, bentity, root));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="roleMemberBentity"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        private SelectRoleTabContent CreateTabContent(IRunningContext runningContext, bool designing, Bentity roleMemberBentity, RequestedTabControl root)
        {
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(roleMemberBentity.EntityName);

            SelectRoleTabContent tabContent = new SelectRoleTabContent(roleMemberBentity);

            Table grid = new Table();
            grid.AddCss(TableCssName.Table, TableCssName.First);
            tabContent.Controls.Add(grid);

            // 授权列
            TableColumn authorizeColumn = Control.Create<TableColumn>();
            authorizeColumn.AddHeadStyle(HtmlStyle.Width, 12);
            // 此列重要，所以不支持个性化
            authorizeColumn.EnableIndividuality = false;
            // 表头表格
            authorizeColumn.Head.Add(Control.Create<TableCell>());
            if (designing)
            {
                authorizeColumn.Body.Add(Control.Create<TableCell>(new AuthorizeHyperlink()));
            }
            else
            {
                authorizeColumn.BodyGroupCreate +=
                    delegate (IRunningContext rc, int groupIndex, ControlCollection container)
                    {
                        Control.Create<TableCell>()
                            .SetGroupIndex(groupIndex)
                            .AppendTo(container)
                            .Append(new AuthorizeHyperlink());
                    };
            }
            authorizeColumn.AppendTo(grid.Controls);

            bentityAppearance.DefaultTable.LoadColumns(runningContext, designing, grid, null);

            tabContent.Controls.Add(Pagination.CreateTableBottom(10));

            return tabContent;
        }
    }
}
