using Ea.Authentication.Sso;
using Ea.Authorization;
using Ea.Customization;
using Ea.Security;
using Ea.Web.Authorization;
using System.Runtime.InteropServices;

namespace Ea.Web.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Administrators | SystemRoles.SuperAdministrators)]
    [GuidAttribute("b5409303-cc96-4bec-9dee-b1e623c80832")] //039340b596ccec4b9deeb1e623c80832
    public sealed class SsoConnectionSettingsConfigure : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            if (SsoConnectionSettings.TryGetCurrent(RunningContext, out SsoConnectionSettings ssoConnectionSettings))
            {
                current.Set(ssoConnectionSettings);
            }
            else
            {
                current.Set(new SsoConnectionSettings());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<SsoConnectionSettings>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = GetString<SsoConnectionSettings>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            HtmlA.Create<SsoConnectionSettingsModify>(RunningContext)
                .SetContent(Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<SsoConnectionSettings>()))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(head.Right);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.Available)));
            cellPanel.CreateFormContent(HtmlText.Boolean<SsoConnectionSettings>(nameof(SsoConnectionSettings.Available), BooleanMeaning.AvailableInavailable));

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.ServerAddress)));
            cellPanel.CreateFormContent(HtmlText.Eval<SsoConnectionSettings>(nameof(SsoConnectionSettings.ServerAddress)));

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.ClientId)));
            cellPanel.CreateFormContent(HtmlText.Eval<SsoConnectionSettings>(nameof(SsoConnectionSettings.ClientId)));

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignKey)));
            cellPanel.CreateFormContent(HtmlText.Eval<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignKey))); ;

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignType)));
            cellPanel.CreateFormContent(HtmlText.EvalResource<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignType))); ;

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.SecretKey)));
            cellPanel.CreateFormContent(HtmlText.Eval<SsoConnectionSettings>(nameof(SsoConnectionSettings.SecretKey))); ;

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.MatchMethod)));
            cellPanel.CreateFormContent(HtmlText.EvalResource<SsoConnectionSettings>(nameof(SsoConnectionSettings.MatchMethod))); ;
        }
    }
}
