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
using Ea.Web.Authorization;
using Ea.Web.Mold;
using System.IO;
using System;
using System.Runtime.InteropServices;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("bbe59303-994a-44dd-919f-2e1655caced1")] //0393e5bb4a99dd44919f2e1655caced1
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DbBackupPostgresql : AbstractPageControl
    {
        HtmlInputString userNameInput;
        HtmlInputString passwordInput;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            OneDimCellPanel panel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(panel);

            panel.CreateFormTitle("数据库");
            panel.CreateFormContent(new HtmlText().AddDataBinding((dataContext, control) =>
            {
                control.As<HtmlText>().Value = control.RunningContext.Actuator<IDao>().Connection.Database;
            }));

            panel.CreateFormTitle("用户名");
            panel.CreateFormContent(userNameInput = new HtmlInputString());

            panel.CreateFormTitle("密码");
            panel.CreateFormContent(passwordInput = new HtmlInputString());

            ButtonsBar buttonsBar = ButtonsBar.CreateBottom();
            buttonsBar.AppendTo(body.Controls);

            new HtmlButton()
                .AddSubmit(Submit)
                .SetFollowupAction(ButtonFollowupAction.None)
                .SetContent(GetString(UsualText.Execute))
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

            string userName = userNameInput.GetPostBackValue();
            string password = passwordInput.GetPostBackValue();
            string filePath = Path.Combine(Util.GetConfigDirectory(), string.Format("postgresql-{0}.sql", DateTime.Now.ToString("yyyyMMddHHmmss")));
            using (IRunningContext runningContext = Kernel.CreateRunningContext())
            {
                IDao dao = runningContext.Actuator<IDao>();
                dao.Driver.BackupDatabase(dao, userName, password, filePath);
            }

            Script.RegisterAfterJs(Script.GetAlertJs($"已备份文件：{filePath}"));
        }
    }
}
