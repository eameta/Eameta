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
using Ea.Customization;
using Ea.Web.Authorization;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Administrators | SystemRoles.SuperAdministrators)]
    [GuidAttribute("3ac28803-c51d-4dea-8e83-1fbf83f8996a")] //0388c23a1dc5ea4d8e831fbf83f8996a
    public sealed class ApplicationCustomConfigure : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(ApplicationCustom.Get(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ApplicationCustom>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = GetString<ApplicationCustom>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            HtmlA.Create<ApplicationCustomModify>(RunningContext)
                .SetContent(Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<ApplicationCustom>()))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(head.Right);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.InternetUrl)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.InternetUrl)));

            cellPanel.CreateFormGroup(GetString(UsualText.DefaultValue));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.PagingSize)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.PagingSize)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.IsInquiringItemCount)));
            cellPanel.CreateFormContent(HtmlText.BooleanProperty<ApplicationCustom>(nameof(ApplicationCustom.IsInquiringItemCount)));

            cellPanel.CreateFormGroup("文件类");

            cellPanel.CreateFormTitle("大小限制说明");
            cellPanel.CreateFormContent(new HtmlDiv()
                .AddCss(FormCssName.FormText)
                .Append(new HtmlText("“文件大小限制”是其他类型文件的默认上限；图片上限、视频上限是独立开关，可大于或小于该默认值；非正数按各自默认值处理。")));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.FileMaxSizeK)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.FileMaxSizeK)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.FileTypes)));
            cellPanel.CreateFormContent(new HtmlDiv().AddCss(TextCssName.TextBreak).Append(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.FileTypes))));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.ImageMaxSizeK)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.ImageMaxSizeK)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.ImageTypes)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.ImageTypes)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.VideoMaxSizeK)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.VideoMaxSizeK)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.VideoTypes)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationCustom>(nameof(ApplicationCustom.VideoTypes)));

        }
    }
}
