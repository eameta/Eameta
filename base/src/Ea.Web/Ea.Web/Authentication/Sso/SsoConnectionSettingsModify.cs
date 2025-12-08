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
    [DesignIgnore]
    [SystemRoleAdd(SystemRoles.Administrators | SystemRoles.SuperAdministrators)]
    [GuidAttribute("b9409303-0e3e-44cc-8384-0eeb0757c8e5")] //039340b93e0ecc4483840eeb0757c8e5
    public sealed class SsoConnectionSettingsModify : AbstractPageControl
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
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<SsoConnectionSettings>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.ServerAddress)));
            cellPanel.CreateFormContent(new PropertyStringInput<SsoConnectionSettings>(nameof(SsoConnectionSettings.ServerAddress)));

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.ClientId)));
            cellPanel.CreateFormContent(new PropertyCombInput<SsoConnectionSettings>(nameof(SsoConnectionSettings.ClientId)));

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignKey)));
            cellPanel.CreateFormContent(new PropertyStringInput<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignKey))); ;

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.SignType)));
            cellPanel.CreateFormContent(new PropertyEnumSelect<SsoConnectionSettings, HashType>(nameof(SsoConnectionSettings.SignType))
            {
                SortEnable = false
            });

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.SecretKey)));
            cellPanel.CreateFormContent(new PropertyStringInput<SsoConnectionSettings>(nameof(SsoConnectionSettings.SecretKey))); ;

            cellPanel.CreateFormTitle(GetPropertyString<SsoConnectionSettings>(nameof(SsoConnectionSettings.MatchMethod)));
            cellPanel.CreateFormContent(new PropertyEnumSelect<SsoConnectionSettings, SsoInfoMatchMethod>(nameof(SsoConnectionSettings.MatchMethod))
            {
                SortEnable = false
            });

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

            SsoConnectionSettings ssoConnectionSettings = DataContext.Get<SsoConnectionSettings>();
            Transact($"修改{GetString<SsoConnectionSettings>()}", Service<ICustomService>().CreateSetCommand(ssoConnectionSettings));
        }
    }
}
