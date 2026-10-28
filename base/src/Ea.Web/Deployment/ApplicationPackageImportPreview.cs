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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Schema;
using Ea.Deployment;
using Ea.Web.UI;

namespace Ea.Web.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(DeploymentConst.PARAM_IMPORT, typeof (Comb), true)]
    [QueryString(DeploymentConst.PARAM_FIRST, typeof(bool), false)]
    [GuidAttribute("bed37403-0e94-4525-8533-c21c2a3400b7")] //0374d3be940e25458533c21c2a3400b7
    internal sealed class ApplicationPackageImportPreview : AbstractPageControl
    {
        private const string DATA_SAFEVERSION = "SAFEVERSION";

        private HtmlClientButton importButton;
        private HtmlDiv messageContainer;

        HtmlDiv unsafeVersionPanel;
        HtmlInputCheckBox unsafeVersionCheckBox;

        HtmlDiv lossSchemaPanel;
        HtmlInputCheckBox lossSchemaCheckBox;
        HtmlCode schemaUpdateContentPanel;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Comb importId = QueryString.Get<Comb>(DeploymentConst.PARAM_IMPORT);
            ApplicationPackage applicationPackage = new ApplicationPackage(Kernel.TempDir.GetDirectoryPath(importId));
            applicationPackage.Initialize(RunningContext);

            ApplicationPackageImporter importer = new ApplicationPackageImporter(importId);
            current.Set(applicationPackage);
            current.Set(applicationPackage.Summary);
            current.Set<bool>(DATA_SAFEVERSION, ApplicationPackage.IsSafe(RunningContext, applicationPackage.Summary));
            current.Set(importer);
            current.Set(importer.GetSchemaDatabaseDifference(RunningContext, applicationPackage));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ApplicationPackage>()
                .Add<ApplicationSummary>()
                .Add<ApplicationPackageImporter>()
                .Add<SchemaDatabaseDifference>()
                .Add<bool>(DATA_SAFEVERSION);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            // 不安全版本提示
            if (DataContext.Get<bool>(DATA_SAFEVERSION))
            {
                unsafeVersionPanel.Visible = false;
            }
            else
            {
                unsafeVersionPanel.Visible = true;
                importButton.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }

            ApplicationPackage applicationPackage = DataContext.Get<ApplicationPackage>();

            SchemaDatabaseDifference databaseDifference = DataContext.Get<SchemaDatabaseDifference>();
            List<SchemaTableDifference> losslessTableDifferences = new List<SchemaTableDifference>();
            List<SchemaTableDifference> lossTableDifferences = new List<SchemaTableDifference>();
            StringBuilder lossCommentBuilder = new StringBuilder();
            StringBuilder losslessCommentBuilder = new StringBuilder();
            foreach(SchemaTableDifference tableDifference in databaseDifference.Tables)
            {
                if (tableDifference.IsLoss())
                {
                    lossTableDifferences.Add(tableDifference);
                    lossCommentBuilder.AppendLine(tableDifference.GetLossComment());
                }
                losslessCommentBuilder.AppendLine(tableDifference.GetLosslessComment());
            }

            if (lossTableDifferences.Count == 0)
            {
                lossSchemaPanel.Visible = false;
            }
            else
            {
                // 架构升级
                schemaUpdateContentPanel.Content = lossCommentBuilder.ToString();
            }

            Comb importId = DataContext.Get<ApplicationPackageImporter>().ImportId;
            bool first = QueryString.Get<bool>(DeploymentConst.PARAM_FIRST, false);

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("new Ea.ApplicationPackageImport(")
                .String(importButton.ClientId)
                .CommaString(lossSchemaCheckBox.ClientId)
                .CommaString(messageContainer.ClientId)
                .CommaString(UrlBuilder.Create<ApplicationPackageImport>(Kernel).Add(DeploymentConst.PARAM_IMPORT, importId).ToAbsoluteUrl(RunningContext, Request))
                .CommaString(UrlBuilder.Create<GetApplicationPackageImportProgress>(Kernel).Add(DeploymentConst.PARAM_IMPORT, importId).ToAbsoluteUrl(RunningContext, Request))
                .CommaString(UrlBuilder.Create<ApplicationPackageImportEnd>(Kernel).Add(DeploymentConst.PARAM_IMPORT, importId).Add(DeploymentConst.PARAM_FIRST, first).ToAbsoluteUrl(RunningContext, Request))
                .Append(");");

            Script.RegisterAfterJs(jsBuilder);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);
            body.Controls.Add(new ApplicationSummaryViewPanel());

            // 不安全版本升级提示和确认
            unsafeVersionPanel = new HtmlDiv()
                .AddCss(AlertCssName.Alert, AlertCssName.AlertWarning)
                .AppendTo<HtmlDiv>(body.Controls);
            new HtmlH5().SetContent("应用包版本降级警告")
                .AppendTo(unsafeVersionPanel.Controls);
            new HtmlP().SetContent("当前应用包版本低于应用的版本！请确认是否要导入此低版本应用包。")
                .AppendTo(unsafeVersionPanel.Controls);
            new HtmlHr().AppendTo(unsafeVersionPanel.Controls);
            unsafeVersionCheckBox = new HtmlInputCheckBox();
            unsafeVersionCheckBox.WrapLabel("允许导入低版本应用包", true, true)
                .AppendTo(new HtmlDiv().AppendTo(unsafeVersionPanel.Controls).Controls);

            // 不安全数据架构升级分析
            lossSchemaPanel = new HtmlDiv().AddCss(AlertCssName.Alert, AlertCssName.AlertWarning).AppendTo<HtmlDiv>(body.Controls);

            new HtmlH5().SetContent("数据架构升级警告")
                .Append(new HtmlSmall().SetContent("以下升级动作可能会导致数据丢失，请确认是否要更新").AddCss(ColorCssName.TextBodySecondary))
                .AppendTo(lossSchemaPanel.Controls);

            schemaUpdateContentPanel = new HtmlCode().AppendTo<HtmlCode>(new HtmlPre().AddCss(BgCssName.BgWhite, SpacingCssName.P3).AppendTo(lossSchemaPanel.Controls).Controls);

            lossSchemaCheckBox = new HtmlInputCheckBox();
            lossSchemaCheckBox.IsShowClientId = true;
            lossSchemaCheckBox.WrapLabel("允许不安全的架构更新", true).AppendTo(new HtmlDiv().AddCss(TextCssName.TextCenter, SpacingCssName.MY3).AppendTo(lossSchemaPanel.Controls).Controls);

            // 按钮区
            ButtonsBar bottom = ButtonsBar.CreateBottom();
            body.Controls.Append(bottom);
            bottom.Right.Add(importButton = new HtmlClientButton());
            importButton.SetContent("导入应用包")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, BtnCssName.BtnPrimary)
                .SetIsShowClientId(true);

            // 消息区
            body.Controls.Add(messageContainer = new HtmlDiv());
            messageContainer.AddCss(AlertCssName.Alert, AlertCssName.AlertInfo, TextCssName.TextStart)
                .AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE)
                .AddStyle(HtmlStyle.Width, 30)
                .AddStyle(HtmlStyle.Margin, "0.5rem auto 0 auto")
                .SetIsShowClientId(true);

            unsafeVersionCheckBox.AddAttribute(HtmlAttribute.Onclick, $"if(this.checked) $('#{importButton.ClientId}').show(); else $('#{importButton.ClientId}').hide();");
        }
    }
}