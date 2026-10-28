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
using Ea.Authorization;
using Ea.Customization;
using Ea.Data;
using Ea.Meta;
using Ea.Web.Authorization;
using Ea.Web.UI;

namespace Ea.Web.Customization
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("253a7f03-384c-43ba-9669-e4c31ad84db2")] //037f3a254c38ba439669e4c31ad84db2
    public sealed class CustomItemList : AbstractPageControl
    {
        private HtmlInputString pathInput;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            EnsureChildControls();

            current.Set(new PagingInfo(20).ToWritable());
            ProdromalCollect(current);
            PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;

            string path;
            if (!pathInput.TryGetPostBackValue(out path))
            {
                path = string.Empty;
            }

            CustomAccessObject cao = RunningContext.Actuator<CustomAccessObject>();
            List<CustomItem> customItems = cao.List(path, ref pagingInfo);

            current.SetMulti(customItems);
            current.Set(pagingInfo.ToWritable());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<WritablePagingInfo>().AddMulti<CustomItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.List0, GetString<CustomItem>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv operationBar = new HtmlDiv();
            head.Right.Add(operationBar);
            operationBar.AddCss(LayoutCssName.Row, FlexCssName.JustifyContentEnd);

            operationBar.Controls.Add(Create<HtmlDiv>(pathInput = new HtmlInputString()).AddCss(LayoutCssName.ColAuto));

            new HtmlButton()
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.Query))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(Create<HtmlDiv>().AddCss(LayoutCssName.ColAuto).AppendTo(operationBar.Controls).Controls);

            HtmlDiv body = CreateBody(Controls)
                .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
                .SetIsShowClientId(true)
                .AppendTo<HtmlDiv>(Controls);

            Table grid = Table.CreateFirst();
            grid.Responsive = false;
            body.Controls.Add(grid);

            grid.ColumnEval<CustomItem>(GetPropertyString<CustomItem>(nameof(CustomItem.Path)), nameof(CustomItem.Path));
            grid.ColumnEval<CustomItem>(GetPropertyString<CustomItem>(UsualProperty.LENGTH), UsualProperty.LENGTH).AddAllCss(TextCssName.TextCenter);
            grid.ColumnEval<CustomItem>(GetPropertyString<CustomItem>(nameof(MetaItem.Version)), nameof(MetaItem.VersionFriendlyName))
                .AddAllCss(TextCssName.TextCenter);
            grid.ColumnHtmlA<CustomItem>(GetString(UsualText.Detail), (htmlA, metaItem) =>
            {
                htmlA.SetResponder<CustomItemDetail>()
                    .AddParameter(AbstractCustomItemPage.PARAM_PATH, metaItem.Path)
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline);
            }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 6);
            /*
            grid.ColumnHtmlA<CustomItem>(GetString(UsualText.Modify), delegate(HtmlA htmlA, CustomItem metaItem)
                                                                                          {
                                                                                              htmlA.SetResponder<CustomItemModify>()
                                                                                                  .AddParameter(AbstractCustomItemPage.PARAM_PATH, metaItem.Path)
                                                                                                  .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline);
                                                                                          }).AddAllCss(TextCssName.TextCenter);*/

            Pagination.CreateTableBottom(10).AppendTo(Controls);
        }
    }
}