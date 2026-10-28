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
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AuthorizeModulePanel : Control
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOGGLE_NONE = "none";
        /// <summary>
        /// 
        /// </summary>
        public const string TOGGLE_MODULE_ONLY = "moduleOnly";
        /// <summary>
        /// 
        /// </summary>
        public const string TOGGLE_PARTIAL = "partial";
        /// <summary>
        /// 
        /// </summary>
        public const string TOGGLE_ALL = "all";

        private readonly HtmlDiv card;
        private readonly HtmlDiv cardHeader;

        private readonly HtmlInputRadio radioClearAll;
        private readonly HtmlLabel labelClearAll;

        private readonly HtmlInputRadio radioModuleOnly;
        private readonly HtmlLabel labelModuleOnly;

        private readonly HtmlInputRadio radioSelectAll;
        private readonly HtmlLabel labelSelectAll;

        /// <summary>
        /// 
        /// </summary>
        public AuthorizeModulePanel()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
            card = new HtmlDiv().AddCss(CardCssName.Card, SpacingCssName.MB2, BgCssName.BgLight, "ea-authorize-module").AppendTo<HtmlDiv>(Controls);
            cardHeader = new HtmlDiv().AddCss(CardCssName.CardHeader).AppendTo<HtmlDiv>(card.Controls);

            HtmlDiv radioButtons = new HtmlDiv().AddAttribute("data-bs-toggle", "buttons")
                .AddCss(BtnGroupCssName.BtnGroup, BtnGroupCssName.BtnGroupSm, BtnGroupCssName.BtnGroup, FloatCssName.FloatEnd, "ea-authorize-toggle-all")
                .AppendTo<HtmlDiv>(cardHeader.Controls);
            CreateToggleButton(radioButtons.Controls, TOGGLE_NONE, out labelClearAll, out radioClearAll);
            CreateToggleButton(radioButtons.Controls, TOGGLE_MODULE_ONLY, out labelModuleOnly, out radioModuleOnly);
            CreateToggleButton(radioButtons.Controls, TOGGLE_ALL, out labelSelectAll, out radioSelectAll);

            HtmlDiv cardBody = new HtmlDiv().AddCss(CardCssName.CardBody).AppendTo<HtmlDiv>(card.Controls);
            // 权限点
            new AuthorizePurviewPointsPanel().AppendTo(cardBody.Controls);
            // 操作
            new AuthorizeOperationsPanel().AppendTo(cardBody.Controls);
            // 表范围
            new AuthorizeBentityPurviewsPanel().AppendTo(cardBody.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="value"></param>
        /// <param name="label"></param>
        /// <param name="radio"></param>
        private static void CreateToggleButton(ControlCollection container, string value, out HtmlLabel label, out HtmlInputRadio radio)
        {
            radio = new HtmlInputRadio() { DefaultCssNameEnable = false }
                .AddCss(BtnCssName.BtnCheck)
                .AppendTo<HtmlInputRadio>(container);
            label = Create<HtmlLabel>()
                .AddCss(BtnCssName.Btn, BtnCssName.BtnSuccess)
                .AppendTo<HtmlLabel>(container);
            radio.Value = value;
            label.ForControl = radio;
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
            RoleRight roleRight = current.Get<RoleRight>();
            ModuleRight moduleRight;
            roleRight.Modules.TryGet(module.Id, out moduleRight);

            string checkStatus;
            if (moduleRight == null || !moduleRight.Value)
            {
                checkStatus = TOGGLE_NONE;
            }
            else
            {
                if (moduleRight.IsAllTrue(RunningContext))
                {
                    checkStatus = TOGGLE_ALL;
                }
                else if (moduleRight.IsAnyTrue())
                {
                    checkStatus = TOGGLE_PARTIAL;
                }
                else
                {
                    checkStatus = TOGGLE_MODULE_ONLY;
                }
            }
            RadioListOptions toggleOptions = new RadioListOptions(JoinUniqueId(UniqueId, "Toggle"), checkStatus);
            current.Set(toggleOptions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<RadioListOptions>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Module module = DataContext.Get<Module>();
            RadioListOptions toggleOptions = DataContext.Get<RadioListOptions>();

            card.AddAttribute("ea-authorize-module", Plain.Serialize(module.Id));
            card.AddAttribute("ea-authorize-module-check-status", toggleOptions.InitialCheckedValue);
            cardHeader.SetContent(module.DisplayName.Get(RunningContext));
            if (toggleOptions.InitialCheckedValue != TOGGLE_NONE)
            {
                // 有选中
                card.AddCss(BorderCssName.BorderSuccess);
                cardHeader.AddCss(BgCssName.BgSuccessSubtle, ColorCssName.TextSuccess);
                if (toggleOptions.InitialCheckedValue == TOGGLE_ALL)
                {
                    // 全部选中
                    labelSelectAll.AddCss(UsualCssName.Active);
                }
                else if (toggleOptions.InitialCheckedValue == TOGGLE_MODULE_ONLY)
                {
                    labelModuleOnly.AddCss(UsualCssName.Active);
                }
            }
            else
            {
                // 无选中
                labelClearAll.AddCss(UsualCssName.Active);
            }

            labelClearAll.SetContent(GetString(UsualText.Empty), HtmlContentPosition.SpaceEnd);
            labelModuleOnly.SetContent(GetString(UsualText.ModuleOnly), HtmlContentPosition.SpaceEnd);
            labelSelectAll.SetContent(GetString(UsualText.All), HtmlContentPosition.SpaceEnd);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);
            Module module = DataContext.Get<Module>();
            RoleRight roleRight = DataContext.Get<RoleRight>();
            RadioListOptions toggleOptions = DataContext.Get<RadioListOptions>();
            string toggleStatus = Request.Form.Get(toggleOptions.Name, TOGGLE_PARTIAL);

            if (toggleStatus == TOGGLE_NONE)
            {
                roleRight.EnsureModule(module).Value = false;
            }
            else
            {
                // moduleOnly, all, partial
                roleRight.EnsureModule(module).Value = true;
            }
        }
    }
}