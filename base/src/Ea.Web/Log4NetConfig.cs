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

using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.Authorization;
using Ea.Web.Customization;
using Ea.Web.Data;
using Ea.Web.Data.Maintain;
using Ea.Web.Deployment;
using Ea.Web.Logging;
using Ea.Web.Mold;
using Ea.Web.Scheduling;
using Ea.Web.UI;

namespace Ea.Web
{
    /// <summary>
    /// 配置log4net的配置文件（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("f3a39303-1531-4498-88af-b782f8df0e68")] //0393a3f33115984488afb782f8df0e68
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class Log4NetConfig: AbstractPageControl
    {
        HtmlDiv filePathView;
        private HtmlTextArea textArea;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string configPath = Path.Combine(Util.GetConfigDirectory(), Program.LOG4NET_CONFIG_NAME);
            string configContent;
            try
            {
                configContent = File.ReadAllText(configPath);
            }
            catch(Exception ex)
            {
                configContent = EaException.MessageAndStack(ex); 
            }
            current.Set(nameof(Log4NetConfig), configContent);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<string>(nameof(Log4NetConfig));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            filePathView.SetContent($"{Path.Combine(Util.GetConfigDirectory(), Program.LOG4NET_CONFIG_NAME)}");
            textArea.InitialValue = DataContext.Get<string>(nameof(Log4NetConfig));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            body.Controls.Add((filePathView = new HtmlDiv()).AddCss(SpacingCssName.MB1, ColorCssName.TextBodyTertiary, TextCssName.Small));
            body.Controls.Add(textArea = new HtmlTextArea() { Rows = 28 }.AddCss(DisplayCssName.DBlock).As<HtmlTextArea>());

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.Save))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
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

            string configPath = Path.Combine(Util.GetConfigDirectory(), Program.LOG4NET_CONFIG_NAME);
            string configContent = textArea.GetPostBackValue();

            // 验证配置是否正确
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(configContent);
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
        }
    }
}
