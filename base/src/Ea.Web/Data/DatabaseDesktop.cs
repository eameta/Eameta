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
using Ea.Caching;
using Ea.Data;
using Ea.Data.Driver;
using Ea.Net;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[Guid("c5e79b03-12d4-4cbf-97d9-ca9c9df84a91")] //039be7c5d412bf4c97d9ca9c9df84a91
public sealed class DatabaseDesktop: AbstractPageControl
{
    HtmlText databaseServerText;
    HtmlText databaseNameText;
    HtmlText databaseTypeText;
    HtmlText databaseVersionStringText;
    HtmlText databaseVersionText;
    HtmlText databaseSizeText;
    HtmlDiv warningPanel;

    /// <summary>
    /// 是否存在错误
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public static bool HasException(IRunningContext runningContext)
    {
        foreach (Entity entity in runningContext.Service<IEntityService>().GetModels(runningContext))
        {
            if (entity.IsView)
            {
                continue;
            }

            foreach (EntityField field in entity.Fields)
            {
                if (!field.Unique)
                {
                    continue;
                }

                if (field.UniqueException != null)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 收集错误
    /// </summary>
    /// <param name="writer"></param>
    private void CollectExceptions(HtmlWriter writer)
    {
        foreach (Entity entity in Service<IEntityService>().GetModels(RunningContext))
        {
            if (entity.IsView)
            {
                continue;
            }

            foreach (EntityField field in entity.Fields)
            {
                if (!field.Unique)
                {
                    continue;
                }

                if (field.UniqueException != null)
                {
                    writer.RenderBeginTag(HtmlTag.P);
                    HttpUtil.HtmlEncode($"{entity.Name}.{field.Name} 唯一约束创建失败！", writer);
                    writer.RenderEndTag();
                }
            }
        }
    }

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

            EncodingStringWriter writer = new EncodingStringWriter();
            using (HtmlWriter htmlWriter = new HtmlWriter(writer))
            {
                CollectExceptions(htmlWriter);
                htmlWriter.Flush();
            }
            warningPanel.SetHtmlContent(writer.ToString());
            warningPanel.IsHiddenIfEmpty = true;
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

        (warningPanel = new HtmlDiv())
            .AddCss(AlertCssName.Alert, AlertCssName.AlertWarning)
            .AppendTo(body.Controls);
    }
}
