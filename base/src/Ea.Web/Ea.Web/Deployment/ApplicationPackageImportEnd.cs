using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Deployment;
using Ea.Web.Mold;
using Ea.Web.UI;

namespace Ea.Web.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(DeploymentConst.PARAM_IMPORT, typeof (Comb), true)]
    [QueryString(DeploymentConst.PARAM_FIRST, typeof(bool), false)]
    [GuidAttribute("0d6e6f03-7b19-4ae3-a027-8722f1c1cbc0")] //036f6e0d197be34aa0278722f1c1cbc0
    internal sealed class ApplicationPackageImportEnd : AbstractPageControl
    {
        private HtmlDiv successPanel;
        private HtmlA sucessGotoHyperlink;
        private HtmlDiv failPanel;
        private HtmlCode logsContent;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Comb importId = QueryString.Get<Comb>(DeploymentConst.PARAM_IMPORT);
            current.Set(ApplicationPackageImporterManager.GetInstance(Kernel).GetProgress(Kernel, importId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ApplicationPackageImportProgress>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            ApplicationPackageImportProgress progress = DataContext.Get<ApplicationPackageImportProgress>();
            if (progress.IsSuccess)
            {
                failPanel.Visible = false;
                successPanel.Content = "导入成功";
                sucessGotoHyperlink.Visible = QueryString.Get<bool>(DeploymentConst.PARAM_FIRST, false);
            }
            else
            {
                successPanel.Visible = false;
                failPanel.Content = "导入失败";
            }
            logsContent.Content = progress.Logs;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(SpacingCssName.MAuto).SetStyleWidthRem(60);

            HtmlDiv center = new HtmlDiv().AddCss(SpacingCssName.PT5, SizingCssName.W75, SpacingCssName.MXAuto).AppendTo<HtmlDiv>(body.Controls);

            successPanel = new HtmlDiv().AddCss(AlertCssName.Alert, AlertCssName.AlertSuccess).AppendTo<HtmlDiv>(center.Controls);
            sucessGotoHyperlink = HtmlA.Create<Default>(RunningContext)
                .SetTarget(AnchorTarget.Top)
                .AddParameter("from", "import")
                .SetContent("返回首页 >>")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLink, SpacingCssName.MS3)
                .AppendTo<HtmlA>(successPanel.Controls);
                
            failPanel = new HtmlDiv().AddCss(AlertCssName.Alert, AlertCssName.AlertDanger).AppendTo<HtmlDiv>(center.Controls);

            HtmlDiv logsPanel = new HtmlDiv();
            body.Controls.Add(logsPanel);
            logsPanel.AddCss(SpacingCssName.P2, SizingCssName.W75, SpacingCssName.MXAuto, BorderCssName.Border, BgCssName.BgLight, BorderCssName.Rounded);
            (logsContent = new HtmlCode()).AppendTo(new HtmlPre().AppendTo(logsPanel.Controls).Controls);
        }
    }
}