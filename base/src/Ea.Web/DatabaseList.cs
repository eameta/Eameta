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
using Ea.Data;
using Ea.Web.Authorization;
using Ea.Web.Mold;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 数据库列表（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("b2d99103-97a1-418b-b767-36eaa46bfe4c")] //0391d9b2a1978b41b76736eaa46bfe4c
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DatabaseList: AbstractPageControl
    {
        /// <summary>
        /// 数据库类型
        /// </summary>
        internal const string PARAM_TYPE = "type";

        /// <summary>
        /// 服务器
        /// </summary>
        internal const string PARAM_SERVER = "server";

        /// <summary>
        /// 端口
        /// </summary>
        internal const string PARAM_PORT = "port";

        HtmlDiv alertPanel;
        HtmlDiv alert2Panel;
        HtmlDiv filePathView;
        HtmlButton button;
        HtmlSpan btnSpinner;
        HtmlSpan btnText;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            var options = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            JsonObject jsonRoot;
            string errorConfigPath = Path.Combine(Util.GetBaseDirectory(), Program.APPSETTING_JSON_ERROR_NAME);
            string configPath = Path.Combine(Util.GetBaseDirectory(), Program.APPSETTING_JSON_NAME);
            try
            {
                if (File.Exists(errorConfigPath))
                {
                    jsonRoot = JsonNode.Parse(File.ReadAllText(errorConfigPath), documentOptions: options).AsObject();
                }
                else
                {
                    jsonRoot = JsonNode.Parse(File.ReadAllText(configPath), documentOptions: options).AsObject();
                }
            }
            catch
            {
                jsonRoot = JsonNode.Parse(File.ReadAllText(configPath), documentOptions: options).AsObject();
            }
            current.Set(jsonRoot);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<JsonObject>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Kernel.Status == KernelStatus.Fatal)
            {
                switch(Kernel.ErrorType)
                {
                    case KernelErrorType.DbConnNull:
                        alertPanel.SetContent("未配置数据库连接，请配置！");
                        alertPanel.AddCss(AlertCssName.AlertInfo);
                        break;

                    case KernelErrorType.DbConnFail:
                        alertPanel.SetContent("连接数据库时发生异常，请检查！");
                        alertPanel.AddCss(AlertCssName.AlertDanger);
                        break;

                    default:
                        alertPanel.SetContent("应用发生致命异常，请检查应用配置！");
                        alertPanel.AddCss(AlertCssName.AlertDanger);
                        break;
                }
            }
            else
            {
                alertPanel.Visible = false;
            }

            if (string.IsNullOrEmpty(Program.Error))
            {
                alert2Panel.Visible = false;
            }
            else
            {
                alert2Panel.SetHtmlContent($"配置文件加载时发生异常<pre>{Program.Error}</pre>");
            }

            filePathView.SetContent(ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            // 提醒1
            alertPanel = new HtmlDiv();
            body.Append(alertPanel.AddCss(AlertCssName.Alert));

            // 提醒2
            alert2Panel = new HtmlDiv();
            body.Append(alert2Panel.AddCss(AlertCssName.Alert, AlertCssName.AlertDanger));

            body.Controls.Add((filePathView = new HtmlDiv()).AddCss(SpacingCssName.MB1, ColorCssName.TextBodyTertiary, TextCssName.Small));
            body.Controls.Add(new AppConfigEaPanel());
            body.Controls.Add(new AppConfigDatabasePanel());

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            button = new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .Append(btnSpinner = new HtmlSpan().AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE).AddCss(SpinnerCssName.SpinnerBorder, SpinnerCssName.SpinnerBorderSm, SpacingCssName.ME1).As<HtmlSpan>(),
                        btnText = new HtmlSpan().SetContent(GetString(UsualText.Save)).As<HtmlSpan>())
                .AppendTo<HtmlButton>(buttonsBar.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Submit(object sender, ButtonEventArgs e)
        {
            Collect();

            string configPath = Path.Combine(Util.GetBaseDirectory(), Program.APPSETTING_JSON_NAME);
            string configContent = JsonSerializer.Serialize(DataContext.Get<JsonObject>(), Program.CreateJsonSerializerOptions());

            // 验证配置是否正确
            try
            {
                Program.CheckConfig(configContent);
            }
            catch (ValidatingException)
            {
                throw;
            }
            catch(Exception ex)
            {
                throw new ValidatingException("配置文件格式错误！", ex);
            }
            
            File.WriteAllText(configPath, configContent);
            btnSpinner.Style.Clear();
            button.AddAttribute(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
            //Register(UrlBuilder.Create<Default>(Kernel).ToAbsoluteUrl(RunningContext, Request), true);
        }
    }
}
