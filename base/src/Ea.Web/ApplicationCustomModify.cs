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
    [DesignIgnore]
    [SystemRoleAdd(SystemRoles.Administrators | SystemRoles.SuperAdministrators)]
    [GuidAttribute("3fc28803-a308-401e-b326-8d10458aba99")] //0388c23f08a31e40b3268d10458aba99
    public sealed class ApplicationCustomModify : AbstractPageControl
    {
        PropertyStringInput<ApplicationCustom> internetUrlInput;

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

            EnsureChildControls();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<ApplicationCustom>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.InternetUrl)));
            cellPanel.CreateFormContent(internetUrlInput = new PropertyStringInput<ApplicationCustom>(nameof(ApplicationCustom.InternetUrl)),
                new InternetUrlHelper());
            internetUrlInput.IsShowClientId = true;

            cellPanel.CreateFormGroup(GetString(UsualText.DefaultValue));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.PagingSize)));
            cellPanel.CreateFormContent(new PropertyInt32Input<ApplicationCustom>(nameof(ApplicationCustom.PagingSize)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.IsInquiringItemCount)));
            cellPanel.CreateFormContent(new PropertyBooleanCheck<ApplicationCustom>(nameof(ApplicationCustom.IsInquiringItemCount))); ;

            cellPanel.CreateFormGroup("文件类");

            cellPanel.CreateFormTitle("大小限制说明");
            cellPanel.CreateFormContent(new HtmlDiv()
                .AddCss(FormCssName.FormText)
                .Append(new HtmlText("“文件大小限制”是其他类型文件的默认上限；图片上限、视频上限是独立开关，可大于或小于该默认值；非正数按各自默认值处理。")));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.FileMaxSizeK)));
            cellPanel.CreateFormContent(new PropertyInt32Input<ApplicationCustom>(nameof(ApplicationCustom.FileMaxSizeK)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.FileTypes)));
            cellPanel.CreateFormContent(new PropertyStringTextArea<ApplicationCustom>(nameof(ApplicationCustom.FileTypes)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.ImageMaxSizeK)));
            cellPanel.CreateFormContent(new PropertyInt32Input<ApplicationCustom>(nameof(ApplicationCustom.ImageMaxSizeK)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.ImageTypes)));
            cellPanel.CreateFormContent(new PropertyStringTextArea<ApplicationCustom>(nameof(ApplicationCustom.ImageTypes)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.VideoMaxSizeK)));
            cellPanel.CreateFormContent(new PropertyInt32Input<ApplicationCustom>(nameof(ApplicationCustom.VideoMaxSizeK)));

            cellPanel.CreateFormTitle(GetPropertyString<ApplicationCustom>(nameof(ApplicationCustom.VideoTypes)));
            cellPanel.CreateFormContent(new PropertyStringTextArea<ApplicationCustom>(nameof(ApplicationCustom.VideoTypes)));


            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            bottom.Right.Add(button);
            button.Submit += Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Submit(object sender, ButtonEventArgs args)
        {
            CollectControl(true);

            ApplicationCustom applicationCustom = DataContext.Get<ApplicationCustom>();
            Transact($"修改{GetString<ApplicationCustom>()}", Service<ICustomService>().CreateSetCommand(applicationCustom));
        }

        #region 互联网地址设置帮助器

        /// <summary>
        /// 互联网地址设置帮助器
        /// </summary>
        private class InternetUrlHelper: Control
        {
            private const string JS = @"(function(fromClient, pathBase){
const l = window.location;
const path = l.protocol + '//' + l.host + pathBase;
fromClient.text(path);
})";

            private readonly HtmlDiv htmlDiv;
            private readonly HtmlSpan fromServerRequest;
            private readonly HtmlSpan fromClient;

            /// <summary>
            /// 
            /// </summary>
            public InternetUrlHelper()
            {
                Controls.Add(htmlDiv = new HtmlDiv());
                htmlDiv.AddCss(FormCssName.FormText);
                htmlDiv.Controls.Add(new HtmlText("服务器端建议地址："));
                htmlDiv.Controls.Add(fromServerRequest = new HtmlSpan());
                htmlDiv.Controls.Add(new HtmlText("，浏览器端建议地址【推荐使用】："));
                htmlDiv.Controls.Add(fromClient = new HtmlSpan());
                fromClient.IsShowClientId = true;
                fromClient.AddCss(ColorCssName.TextSuccess, TextCssName.FontWeightBold);
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                fromServerRequest.SetContent($"{Request.Raw.Scheme}://{Request.Raw.Host}{Request.PathBase}");

                Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(")
                    .JQuery(fromClient)
                    .Comma().String(Request.PathBase)
                    .Append(");"));
            }
        }

        #endregion
    }
}
