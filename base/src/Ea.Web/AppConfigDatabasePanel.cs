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

using Ea.Data.Driver;
using Ea.Security;
using Ea.Web.UI;
using Quartz.Util;
using System;
using System.Text.Json.Nodes;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AppConfigDatabasePanel: Control
    {
        private const string JS = @"(function(options){
  var typeEl = $(options.type),
    serverEl = $(options.server),
    portEl = $(options.port);
  $(options.hyperlink).on('click', function(){
    var url = options.url + '?' + $.params({type: typeEl.val(), server: serverEl.val(), port: portEl.val()});
    Ea.modal(url, 'Large');
  });
})";

        readonly HtmlText title;

        readonly HtmlText databaseTypeTitle;
        readonly HtmlSelect<DatabaseType> databaseTypeSelect;

        readonly HtmlText serverTitle;
        readonly HtmlInputString serverInput;

        readonly HtmlText portTitle;
        readonly HtmlInputInt32 portInput;

        readonly HtmlA createDatabaseHyperlink;

        readonly HtmlText userIdTitle;
        readonly HtmlInputString userIdInput;

        readonly HtmlText passwordTitle;
        readonly HtmlInputString passwordInput;

        readonly HtmlText databaseTitle;
        readonly HtmlInputString databaseInput;

        readonly HtmlText connectionTimeoutTitle;
        readonly HtmlInputInt32 connectionTimeoutInput;

        readonly HtmlText othersTitle;
        readonly HtmlInputString othersInput;

        readonly HtmlText skipSchemaSynchronizationTitle;
        readonly BooleanCheckBox skipSchemaSynchronizationInput;

        readonly HtmlDiv tryConnectAlert;
        readonly HtmlButton tryConnectButton;

        /*
        readonly HtmlText sslModeTitle;
        readonly HtmlInputCheckBox sslModeInput;

        readonly HtmlText sslRootCertificateFileTitle;
        readonly HtmlInputString sslRootCertificateFileInput;

        readonly HtmlText sslCertificateFileTitle;
        readonly HtmlInputString sslCertificateFileInput;

        readonly HtmlText sslKeyFileTitle;
        readonly HtmlInputString sslKeyFileInput;

        readonly HtmlText sslPasswordTitle;
        readonly HtmlInputString sslPasswordInput;
        */

        /// <summary>
        /// 
        /// </summary>
        public AppConfigDatabasePanel()
        {
            HtmlFieldset fieldset = new HtmlFieldset()
                .AddTitle(title = new HtmlText())
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            fieldset.AddBody(cellPanel);

            cellPanel.CreateFormTitle(databaseTypeTitle = new HtmlText());
            cellPanel.CreateFormContent(databaseTypeSelect = new HtmlSelect<DatabaseType>()
                .SetIsPostBackOnChanged(true).As<HtmlSelect<DatabaseType>>());
            databaseTypeSelect.EnhancePluginEnable = false;
            databaseTypeSelect.IsShowClientId = true;

            cellPanel.CreateFormTitle(serverTitle = new HtmlText());
            cellPanel.CreateFormContent(serverInput = new HtmlInputString());
            serverInput.IsShowClientId = true;

            cellPanel.CreateFormTitle(portTitle = new HtmlText());
            cellPanel.CreateFormContent(portInput = new HtmlInputInt32());
            portInput.EmptyInputEnable = true;
            portInput.IsShowClientId = true;

            cellPanel.CreateFormTitle();
            cellPanel.CreateFormContent(createDatabaseHyperlink = new HtmlA());
            createDatabaseHyperlink.IsShowClientId = true;
            // 暂不实现
            createDatabaseHyperlink.Visible = false;

            cellPanel.CreateFormTitle(databaseTitle = new HtmlText());
            cellPanel.CreateFormContent(databaseInput = new HtmlInputString());

            cellPanel.CreateFormTitle(userIdTitle = new HtmlText());
            cellPanel.CreateFormContent(userIdInput = new HtmlInputString());

            cellPanel.CreateFormTitle(passwordTitle = new HtmlText());
            cellPanel.CreateFormContent(passwordInput = new HtmlInputString());

            /*
            cellPanel.CreateFormTitle(sslModeTitle = new HtmlText());
            cellPanel.CreateFormContent(sslModeInput = new HtmlInputCheckBox());
            sslModeInput.IsPostBackOnClick = true;

            cellPanel.CreateFormTitle(sslRootCertificateFileTitle = new HtmlText());
            cellPanel.CreateFormContent(sslRootCertificateFileInput = new HtmlInputString());

            cellPanel.CreateFormTitle(sslCertificateFileTitle = new HtmlText());
            cellPanel.CreateFormContent(sslCertificateFileInput = new HtmlInputString());

            cellPanel.CreateFormTitle(sslKeyFileTitle = new HtmlText());
            cellPanel.CreateFormContent(sslKeyFileInput = new HtmlInputString());

            cellPanel.CreateFormTitle(sslPasswordTitle = new HtmlText());
            cellPanel.CreateFormContent(sslPasswordInput = new HtmlInputString());
            */

            cellPanel.CreateFormTitle(connectionTimeoutTitle = new HtmlText());
            cellPanel.CreateFormContent(connectionTimeoutInput = new HtmlInputInt32());
            connectionTimeoutInput.EmptyInputEnable = true;
            connectionTimeoutInput.EmptyInputValue = 0;

            cellPanel.CreateFormTitle(othersTitle = new HtmlText());
            cellPanel.CreateFormContent(othersInput = new HtmlInputString());

            cellPanel.CreateFormTitle(skipSchemaSynchronizationTitle = new HtmlText());
            cellPanel.CreateFormContent((skipSchemaSynchronizationInput = new()).ToSwitch(false));

            cellPanel.CreateFormTitle();
            cellPanel.CreateFormContent(tryConnectButton = new HtmlButton());
            tryConnectButton.AddSubmit(TryConnect)
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary, BtnCssName.BtnSmall);

            fieldset.AddBody(tryConnectAlert = new());
            tryConnectAlert.Visible = false;
            tryConnectAlert.AddCss(AlertCssName.Alert, SpacingCssName.PY1, SpacingCssName.MB1);
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureDatabaseTypeSelectOptions()
        {
            if (databaseTypeSelect.Options.Count > 0)
            {
                return;
            }

            foreach (DatabaseType item in EnumUtil.GetValuesOrSingleValues(typeof(DatabaseType)))
            {
                if (item == DatabaseType.Unknown || item == DatabaseType.Sqlite)
                {
                    continue;
                }
                databaseTypeSelect.AddOption(GetString(item), item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            title.Value = GetString<DataConfigurationSection>();
            databaseTypeTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.DatabaseType));
            serverTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.Server));
            portTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.Port));
            userIdTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.UserId));
            passwordTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.Password));
            databaseTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.Database));
            /*
            sslModeTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractPostgreSqlConnectionString.SslMode));
            sslRootCertificateFileTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractPostgreSqlConnectionString.SslRootCertificateFile));
            sslCertificateFileTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractPostgreSqlConnectionString.SslCertificateFile));
            sslKeyFileTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractPostgreSqlConnectionString.SslKeyFile));
            sslPasswordTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractPostgreSqlConnectionString.SslPassword));
            */

            connectionTimeoutTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.ConnectionTimeout));
            connectionTimeoutInput.SetPlaceHolder(GetString(UsualText.DefaultBrackets));
            othersTitle.Value = GetPropertyString<AbstractConnectionString>(nameof(AbstractConnectionString.Others));
            skipSchemaSynchronizationTitle.Value = GetPropertyString<DataConfigurationSection>(nameof(DataConfigurationSection.SkipSchemaSynchronization));
            tryConnectButton.SetContent("测试数据库连接");

            JsonObject jsonRoot = DataContext.Get<JsonObject>();
            JsonNode jsonData = jsonRoot[DataConfigurationSection.CONFIGURATION_SECTION];

            DataConfigurationSection dataConfigurationSection = jsonData == null ? new DataConfigurationSection() : new DataConfigurationSection(jsonData);
            EnsureDatabaseTypeSelectOptions();
            databaseTypeSelect.InitialValue = dataConfigurationSection.Type;
            DatabaseType databaseType = databaseTypeSelect.GetCurrentValue();

            AbstractConnectionString connectionString = AbstractDriver.CreateConnectionString(databaseType);
            if (dataConfigurationSection.ConnectionString != null && !dataConfigurationSection.ConnectionString.GetIsNull())
            {
                connectionString.Load(dataConfigurationSection.ConnectionString.GetValue());
            }

            serverInput.InitialValue = connectionString.Server;
            portInput.InitialValue = connectionString.Port;
            portInput.EmptyInputValue = connectionString.PortDefault;
            portInput.SetPlaceHolder(Formatter.String(Kernel, UsualTextTemplate.DefaultValue0, connectionString.PortDefault));

            // 创建数据库链接
            Ea.Json.JsonObject options = new Ea.Json.JsonObject()
                .AddValue("type", databaseTypeSelect.ClientId)
                .AddValue("server", serverInput.ClientId)
                .AddValue("port", portInput.ClientId)
                .AddValue("hyperlink", createDatabaseHyperlink.ClientId)
                .AddValue("url", UrlBuilder.Create<DatabaseList>(Kernel).ToAbsoluteUrl(RunningContext, Request));
            Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(").Append(options).Append(");"));
            createDatabaseHyperlink.SetContent("新建数据库")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLink, BtnCssName.BtnInline);

            userIdInput.InitialValue = connectionString.UserId;
            passwordInput.InitialValue = connectionString.Password;
            databaseInput.InitialValue = connectionString.Database;

            //sslPasswordInput.InitialValue = connectionString.SslPassword;

            connectionTimeoutInput.InitialValue = connectionString.ConnectionTimeout;
            othersInput.InitialValue = connectionString.Others;

            skipSchemaSynchronizationInput.InitialChecked = dataConfigurationSection.SkipSchemaSynchronization;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TryConnect(object sender, ButtonEventArgs e)
        {
            try
            {
                TryConnect();
                tryConnectAlert.Visible = true;
                tryConnectAlert.AddCss(AlertCssName.Alert, AlertCssName.AlertSuccess);
                tryConnectAlert.SetContent("数据库连接成功！");
                Script.RegisterAfterJs(Script.GetAlertJs("数据库连接成功！"));
            }
            catch (Exception ex)
            {
                tryConnectAlert.Visible = true;
                tryConnectAlert.AddCss(AlertCssName.Alert, AlertCssName.AlertDanger);
                tryConnectAlert.SetContent(ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private AbstractConnectionString TryConnect()
        {
            EnsureDatabaseTypeSelectOptions();
            DatabaseType databaseType = databaseTypeSelect.GetCurrentValue();
            AbstractConnectionString connectionString = AbstractDriver.CreateConnectionString(databaseType);
            connectionString.Server = serverInput.GetPostBackValue();
            portInput.EmptyInputValue = connectionString.PortDefault;
            connectionString.Port = portInput.GetPostBackValue();
            connectionString.UserId = userIdInput.GetPostBackValue();
            connectionString.Password = passwordInput.GetPostBackValue();
            connectionString.Database = databaseInput.GetPostBackValue();

            /*
            if (sslModeInput.IsChecked())
            {
                connectionString.SslMode = "Require";
                connectionString.SslRootCertificateFile = sslRootCertificateFileInput.GetPostBackValue();
                connectionString.SslCertificateFile = sslCertificateFileInput.GetPostBackValue();
                connectionString.SslKeyFile = sslKeyFileInput.GetPostBackValue();
                connectionString.SslPassword = sslPasswordInput.GetPostBackValue();
            }*/

            // 尝试连接前指定较短时间，以免长时间等待
            connectionString.ConnectionTimeout = 10;
            connectionString.Others = othersInput.GetPostBackValue();

            try
            {
                connectionString.TryConnect(RunningContext);
            }
            catch (Exception ex)
            {
                throw new ValidatingException("尝试连接数据库失败，请检查连接参数！", ex);
            }

            connectionString.ConnectionTimeout = connectionTimeoutInput.GetPostBackValue();
            return connectionString;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            AbstractConnectionString connectionString = TryConnect();

            connectionString.ConnectionTimeout = connectionTimeoutInput.GetPostBackValue();
            string plainConnectionString = connectionString.ToString(true, true);
            string debugConnectionString = connectionString.ToString(false, false);
            string iv = AesCrypt.GenerateIv();
            string protectedConnectionString = AesCrypt.Encrypt(iv, plainConnectionString);

            JsonObject jsonRoot = DataContext.Get<JsonObject>();
            JsonObject jsonData;
            if (jsonRoot.ContainsKey(DataConfigurationSection.CONFIGURATION_SECTION))
            {
                jsonData = jsonRoot[DataConfigurationSection.CONFIGURATION_SECTION].AsObject();
            }
            else
            {
                jsonData = new JsonObject();
                jsonRoot.Add(DataConfigurationSection.CONFIGURATION_SECTION, jsonData);
            }

            jsonData[nameof(DataConfigurationSection.Type)] = connectionString.DatabaseType.ToString();
            jsonData[nameof(DataConfigurationSection.SkipSchemaSynchronization)] = JsonValue.Create(skipSchemaSynchronizationInput.IsChecked());
            
            JsonObject connStrNode;
            if (jsonData.ContainsKey(nameof(DataConfigurationSection.ConnectionString)))
            {
                connStrNode = jsonData[nameof(DataConfigurationSection.ConnectionString)].AsObject();
            }
            else
            {
                jsonData.Add(nameof(DataConfigurationSection.ConnectionString), connStrNode = new JsonObject());
            }

            connStrNode[nameof(DatabaseConnectionString.IsPlain)] = JsonValue.Create(false);
            connStrNode[nameof(DatabaseConnectionString.Plain)] = JsonValue.Create(string.Empty);
            connStrNode[nameof(DatabaseConnectionString.Protected)] = JsonValue.Create(protectedConnectionString);
            connStrNode[nameof(DatabaseConnectionString.Iv)] = JsonValue.Create(iv);
        }
    }
}
