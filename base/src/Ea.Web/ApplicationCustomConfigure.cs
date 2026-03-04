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
