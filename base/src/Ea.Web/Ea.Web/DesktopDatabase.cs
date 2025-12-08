using Ea.Authorization;
using Ea.Caching;
using Ea.Data;
using Ea.Data.Driver;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[GuidAttribute("c5e79b03-12d4-4cbf-97d9-ca9c9df84a91")] //039be7c5d412bf4c97d9ca9c9df84a91
public sealed class DesktopDatabase: AbstractPageControl
{
    HtmlText databaseServerText;
    HtmlText databaseNameText;
    HtmlText databaseTypeText;
    HtmlText databaseVersionStringText;
    HtmlText databaseVersionText;
    HtmlText databaseSizeText;

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        EnsureChildControls();

        try
        {
            IDao dao = RunningContext.Actuator<IDao>();
            AbstractDriver driver = dao.Driver;
            AbstractConnectionString connectionString = AbstractDriver.CreateConnectionString(driver.DatabaseType);
            connectionString.Load(DataConfigurationSection.GetCurrent().ConnectionString.GetValue());

            databaseServerText.Value = connectionString.Server;
            databaseTypeText.Value = GetString(driver.DatabaseType);
            databaseNameText.Value = connectionString.Database;
            databaseVersionStringText.Value = driver.GetDbVersionString(dao);
            databaseVersionText.Value = driver.GetDbVersion(dao).ToString();
            databaseSizeText.Value = Formatter.MemorySize(driver.GetDbSize(dao));
        }
        catch (Exception ex)
        {
            databaseNameText.Value = EaException.MessageAndStack(ex);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = CreateBody(Controls);

        OneDimCellPanel panel = OneDimCellPanel.CreateOneGroupForm();

        panel.CreateFormTitle("服务器");
        panel.CreateFormContent(databaseServerText = new HtmlText());

        panel.CreateFormTitle("数据库类型");
        panel.CreateFormContent(databaseTypeText = new HtmlText());

        panel.CreateFormTitle("数据库版本");
        panel.CreateFormContent(databaseVersionStringText = new HtmlText());

        panel.CreateFormTitle("数据库版本Ⅱ");
        panel.CreateFormContent(databaseVersionText = new HtmlText());

        panel.CreateFormTitle("库名");
        panel.CreateFormContent(databaseNameText = new HtmlText());

        panel.CreateFormTitle("大小");
        panel.CreateFormContent(databaseSizeText = new HtmlText());

        panel.AppendTo<OneDimCellPanel>(body.Controls);
    }
}
