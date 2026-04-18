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
    /// 诊断者白名单（仅允许诊断者组进入）
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("99c79303-2a54-4731-9547-e42fc123fae9")] //0393c799542a31479547e42fc123fae9
    [PageTypeAttribute(PageType.Mdi, FormType.Normal)]
    internal sealed class DiagnosisAccessWhitelist: AbstractPageControl
    {
        HtmlDiv filePathView;
        private HtmlDiv textArea;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string filePath = Path.Combine(Util.GetConfigDirectory(), Program.DIAGNOSIS_ACCESS_WHITELIST);
            string fileContent;
            try
            {
                if (File.Exists(filePath))
                {
                    fileContent = File.ReadAllText(filePath);
                }
                else
                {
                    fileContent = string.Empty;
                }
            }
            catch(Exception ex)
            {
                fileContent = EaException.MessageAndStack(ex); 
            }
            current.Set(nameof(DiagnosisAccessWhitelist), fileContent);

            current.SetMulti(Program.GetAllDiagnosisAccesses());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<string>(nameof(DiagnosisAccessWhitelist))
                .AddMulti<DiagnosisAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            filePathView.SetContent($"{Path.Combine(Util.GetConfigDirectory(), Program.DIAGNOSIS_ACCESS_WHITELIST)}");
            textArea.SetContent(DataContext.Get<string>(nameof(DiagnosisAccessWhitelist)));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            HtmlFieldset configFieldset = new HtmlFieldset()
                .AddTitle("白名单")
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(body.Controls);

            ButtonsBar header = ButtonsBar.CreateTop();
            header.AppendTo(configFieldset.Body);
            new HtmlA()
                .SetResponder<DiagnosisAccessAdd>()
                .SetContent(GetString(UsualText.Add))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline)
                .AppendTo(header.Right);

            Table table = Table.CreateSecond();
            configFieldset.Body.Add(table);

            table.ColumnEval<DiagnosisAccess>(GetPropertyString<DiagnosisAccess>(nameof(DiagnosisAccess.Ip)), nameof(DiagnosisAccess.Ip));
            table.ColumnEval<DiagnosisAccess>(GetPropertyString<DiagnosisAccess>(nameof(DiagnosisAccess.CreatingAt)), nameof(DiagnosisAccess.CreatingAt));
            table.ColumnEval<DiagnosisAccess>(GetPropertyString<DiagnosisAccess>(nameof(DiagnosisAccess.Comment)), nameof(DiagnosisAccess.Comment));
            table.ColumnWith<DeleteButton>(GetString(UsualText.Delete), button => button.SetFollowupAction(ButtonFollowupAction.None).AddCss(BtnCssName.Btn, BtnCssName.BtnDanger, BtnCssName.BtnInline))
                .AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 6);

            HtmlFieldset textFieldset = new HtmlFieldset()
                .AddTitle("白名单临时缓存")
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(body.Controls);

            textFieldset.Body.Add((filePathView = new HtmlDiv()).AddCss(SpacingCssName.MB1, ColorCssName.TextBodyTertiary, TextCssName.Small));
            textFieldset.Body.Add(textArea = new HtmlDiv());
            textArea.AddCss(FormCssName.FormControlPlainText, TextCssName.TextBreak);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DeleteButton: HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                SetContent(GetString(UsualText.Delete));
                Argument = DataContext.Get<DiagnosisAccess>().Ip.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);

                IPAddress ipAddress = IPAddress.Parse(eventArgument);
                Program.DeleteDiagnosisAccess(ipAddress);
                DirtyDataContext<DiagnosisAccess>();
            }
        }
    }
}
