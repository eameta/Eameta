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

using Ea.Deployment;
using Ea.Meta;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ApplicationSummaryViewPanel: Control, INamingContainer
    {
        MetaView basicMetaView;
        MetaView specialMetaView;
        MetaView implementMetaView;

        /// <summary>
        /// 
        /// </summary>
        public bool ForExport
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();
            basicMetaView.ForExport = specialMetaView.ForExport = implementMetaView.ForExport = ForExport;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            Controls.Add(cellPanel);

            // 应用名称
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.DisplayName)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationSummary>(nameof(ApplicationSummary.DisplayName)));

            // 证书
            cellPanel.CreateFormTitle(GetString<DigitalIdentityCredential>());
            cellPanel.CreateFormContent(new CredentialView());

            // 应用标识
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.ApplicationId)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationSummary>(nameof(ApplicationSummary.ApplicationId)));

            // 模型来源
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.MetaModelSource)));
            cellPanel.CreateFormContent(HtmlText.EvalResource<ApplicationSummary>(nameof(ApplicationSummary.MetaModelSource)));

            // 运行库版本
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.RuntimeVersion)));
            cellPanel.CreateFormContent(HtmlText.Eval<ApplicationSummary>(nameof(ApplicationSummary.RuntimeVersion)));

            // 基础级元数据
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.BasicMeta)));
            cellPanel.CreateFormContent(basicMetaView = new MetaView(nameof(ApplicationSummary.BasicMeta), MetaStoreType.Basic));

            // 行业级元数据
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.SpecialMeta)));
            cellPanel.CreateFormContent(specialMetaView = new MetaView(nameof(ApplicationSummary.SpecialMeta), MetaStoreType.Special));

            // 实施级元数据
            cellPanel.CreateFormTitle(GetPropertyString<ApplicationSummary>(nameof(ApplicationSummary.ImplementMeta)));
            cellPanel.CreateFormContent(implementMetaView = new MetaView(nameof(ApplicationSummary.ImplementMeta), MetaStoreType.Implement));

            // 常量数据
            cellPanel.CreateFormTitle("常量数据");
            cellPanel.CreateFormContent(new HtmlText().AddDataBinding<ApplicationSummary>((control, summary) =>
            {
                control.As<HtmlText>().Value = $"共{summary.ConstEntityCount}个表，{summary.ConstRecorderCount}条记录";
            }));

            // 初始数据
            cellPanel.CreateFormTitle("初始数据");
            cellPanel.CreateFormContent(new HtmlText().AddDataBinding<ApplicationSummary>((control, summary) =>
            {
                control.As<HtmlText>().Value = $"共{summary.InitialEntityCount}个表，{summary.InitialRecorderCount}条记录";
            }));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class MetaView : Control
        {
            private readonly MetaStoreType storeType;
            private readonly HtmlDiv countView;
            private readonly HtmlSpan noneView;
            private readonly HtmlDiv versionView;
            private readonly HtmlSpan versionTitle;
            private readonly HtmlSpan packageVersionView;
            private readonly HtmlSpan fromTo;
            private readonly HtmlSpan applicationVersionView;
            private readonly string propertyName;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="propertyName"></param>
            /// <param name="storeType"></param>
            public MetaView(string propertyName, MetaStoreType storeType)
            {
                this.storeType = storeType;
                (countView = new HtmlDiv()).AddCss(FormCssName.FormControlPlainText).AppendTo(Controls);
                Controls.Add((noneView = new HtmlSpan()).AddCss(ColorCssName.TextBodySecondary));
                Controls.Add((versionView = new HtmlDiv()).AddCss(FormCssName.FormText));
                versionView.Controls.Add((versionTitle = new HtmlSpan()).AddCss(ColorCssName.TextBodyTertiary, SpacingCssName.MB1));
                (applicationVersionView = new HtmlSpan()).AppendTo(versionView.Controls);
                versionView.Controls.Add((fromTo = new HtmlSpan()).SetContent("→").AddCss(ColorCssName.TextBodyTertiary, SpacingCssName.MX1));
                (packageVersionView = new HtmlSpan()).AppendTo(versionView.Controls);
                this.propertyName = propertyName;
            }

            /// <summary>
            /// 
            /// </summary>
            public bool ForExport
            {
                get;
                set;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                ApplicationSummary applicationSummary = DataContext.Get<ApplicationSummary>();
                ApplicationMetaSummary metaSummary = Eval.Do<ApplicationMetaSummary>(Kernel, applicationSummary, propertyName);

                if (metaSummary == null)
                {
                    countView.Visible = false;
                    versionView.Visible = false;
                    noneView.SetContent("<无>");
                }
                else
                {
                    noneView.Visible = false;
                    countView.SetContent(Plain.Serialize(metaSummary.Count));
                    versionTitle.SetContent(Formatter.String(Kernel, UsualTextTemplate.Colon0, UsualText.Version));

                    packageVersionView.SetContent(String.Format("{0}({1})", metaSummary.Version, MetaUtil.BuildFriendlyVersion(metaSummary.Version)));

                    // 导入时显示
                    if (ForExport)
                    {
                        applicationVersionView.SetVisible(false);
                        fromTo.SetVisible(false);
                    }
                    else
                    {
                        long applicationVersion = MetaUtil.GetStorage(Kernel, storeType).GetMaxVersion(RunningContext);
                        applicationVersionView.SetVisible(true);
                        applicationVersionView.SetContent(String.Format("{0}({1})", applicationVersion, MetaUtil.BuildFriendlyVersion(applicationVersion)));
                        fromTo.SetVisible(true);

                        // 设计包版本低于应用当前版本
                        if (metaSummary.Version < applicationVersion)
                        {
                            // 降级
                            packageVersionView.AddCss(ColorCssName.TextDanger);
                        }
                        else if (metaSummary.Version > applicationVersion)
                        {
                            // 升级
                            packageVersionView.AddCss(ColorCssName.TextSuccess);
                        }
                    }
                }
            }
        }
    }
}
