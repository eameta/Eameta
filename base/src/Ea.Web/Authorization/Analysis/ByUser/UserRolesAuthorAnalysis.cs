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
using Ea.Web.Data;
using Ea.Web.UI;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Authorization.Analysis.ByUser
{
    /// <summary>
    /// 用户各角色模块权限分析
    /// </summary>
    [QueryString(PARAM_USER_KEY, typeof(DataKey), true)]
    [QueryString(PARAM_MODULE, typeof(Comb), true)]
    [GuidAttribute("33a29203-5ce1-404a-87cc-c9505c0b2f5a")] //0392a233e15c4a4087ccc9505c0b2f5a
    sealed class UserRolesAuthorAnalysis: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_USER_KEY = "user";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_MODULE = "module";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            DataKey userKey = QueryString.Get<DataKey>(PARAM_USER_KEY);
            current.Set(userKey);
            Module module = Service<IModuleService>().Get(QueryString.Get<Comb>(PARAM_MODULE));
            current.Set(module);

            UserRoles userRoles = Service<IUserRoleService>().GetRoles(RunningContext, userKey);
            List<RoleRight> roleRights = new List<RoleRight>();
            foreach (DataKey roleKey in userRoles.RoleKeys)
            {
                RoleRight roleRight = Service<IRightService>().GetRoleRight(RunningContext, roleKey);
                if (!roleRight.IsEmpty && roleRight.EnsureModule(module).Value)
                {
                    roleRights.Add(roleRight);
                }
            }
            current.SetMulti(roleRights);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DataKey>().Add<Module>().AddMulti<RoleRight>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetString(UsualText.User));
            HtmlText htmlText = new HtmlText()
                .AddDataBinding<DataKey>((control, dataKey) =>
                {
                    control.As<HtmlText>().Value = Inquiry.GetToken(control.RunningContext, dataKey);
                })
                .As<HtmlText>();
            cellPanel.CreateFormContent(htmlText);

            cellPanel.CreateFormTitle(GetString<Module>());
            cellPanel.CreateFormContent(new HtmlText()
                .AddDataBinding<Module>((control, module) =>
                {
                    control.As<HtmlText>().Value = module.FullDisplayName.Get(control.RunningContext);
                }));

            HtmlDiv row = new HtmlDiv()
                .AddCss(LayoutCssName.Row, LayoutCssName.RowCols3, LayoutCssName.G3)
                .AppendTo<HtmlDiv>(body.Controls);

            Repeater repeater = new Repeater();
            row.Controls.Add(repeater);
            repeater.ItemGroupCreate += ItemGroupCreate;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
            container.Add(repeaterItem);

            new UserRoleModuleAuthorAnalysis().AppendTo(new HtmlDiv().AddCss(LayoutCssName.Col).AppendTo(repeaterItem.Controls).Controls);
        }
    }
}
