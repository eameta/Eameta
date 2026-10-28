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
using Ea.Data.Expressive;
using Ea.Globalization;
using Ea.Web.Data;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI.Presentation;
using Ea.Web.UI.Presentation.Dynamic;
using Ea.Xml;
using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 翻页条控件，为了便于理解，这里采用Number
    /// </summary>
    [ControlTag(ControlTag.Nav)]
    [XmlSerializable(IgnoreProperties = new string[]{ nameof(IsShowClientId) })]
    [HtmlTag(HtmlTag.Ul)]
    [Children]
    [DataItemResourceRequirement(typeof(PagingInfo))]
    [GuidAttribute("bad77403-f48f-499a-997f-cb4049e6f568")] //0374d7ba8ff49a49997fcb4049e6f568
    public sealed class Pagination : AbstractHtmlContainerElementControl
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public Pagination()
            : base(HtmlTag.Ul, DataResourceCreatingType.Inherit)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            PaginationOptions pagerOptions = new PaginationOptions();
            pagerOptions.VariableName = ClientId;
            current.Set(pagerOptions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<PaginationOptions>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<WritablePagingInfo>())
            {
                Visible = false;
                return;
            }

            PaginationOptions options = DataContext.Get<PaginationOptions>();
            WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();

            Script.RegisterAfterJs(new JavascriptBuilder()
                                                .Append("window.").Append(options.VariableName).Append("=new Ea.UI.FormPager(")
                                                .String(ClientId)
                                                .CommaString(UniqueId)
                                                .CommaInt32(pagingInfo.Size)
                                                .CommaInt32(pagingInfo.Number)
                                                .Append(")")
                                                .ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            int[] array;
            try
            {
                if (!Form.TryGet(UniqueId, out array) || array.Length != 2)
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.Warn("Pagination error.", ex);
                Register(ex);
                return;
            }

            WritablePagingInfo pagingInfo = DataContext.Get<WritablePagingInfo>();
            pagingInfo.Change(array[0], array[1] - 1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(PaginationCssName.Pager);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public static Pagination CreateTableBottom(int maxCount)
        {
            Pagination pager = new Pagination();
            LoadTableBottom(pager, maxCount);
            return pager;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="maxCount"></param>
        public static void LoadTableBottom(Pagination pagination, int maxCount)
        {
            ArgumentValidation.CheckNull(nameof(pagination), pagination);
            ArgumentValidation.CheckNull(nameof(maxCount), maxCount);
            pagination.AddCss(PaginationCssName.Pagination, PaginationCssName.Pager, FlexCssName.JustifyContentEnd);

            Create<HtmlFormatText>(new PagingInfoText(PagingInfoType.ItemCount))
                .SetFormat(new EnumText(UsualTextTemplate.Records))
                .AppendTo(Create<HtmlSpan>().AddCss(PaginationCssName.PageLink).AppendTo(Create<HtmlLi>().AddCss(PaginationCssName.PageItem, PaginationCssName.PageText).AppendTo(pagination.Controls).Controls).Controls);

            Create<PaginationSetSize>()
                .AddCss(PaginationCssName.PageLink, DropdownCssName.DropdownToggle)
                .AppendTo(Create<HtmlLi>().AddCss(PaginationCssName.PageItem).AppendTo(pagination.Controls).Controls);

            /*
            Create<PagerFirstHyperlink>()
                .SetHtmlContent("&laquo;")
                .AddCss(PagerCssName.PageLink)
                .AppendTo(Create<HtmlLi>().AddCss(PagerCssName.PageItem).AppendTo(pager.Controls).Controls);
            */

            new PaginationNumericalHyperlinks(maxCount).AppendTo(Create<HtmlLi>().AddCss(PaginationCssName.PageItem).AppendTo(pagination.Controls).Controls);

            /*
            Create<PagerLastHyperlink>()
                .SetHtmlContent("&raquo;")
                .AddCss(PagerCssName.PageLink)
                .AppendTo(Create<HtmlLi>().AddCss(PagerCssName.PageItem).AppendTo(pager.Controls).Controls);
            */
        }
    }
}