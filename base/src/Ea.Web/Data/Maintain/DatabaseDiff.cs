using Ea.Authorization;
using Ea.Data;
using Ea.Data.Schema;
using Ea.Web.Authorization;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 数据库结构对比
    /// </summary>
    [GuidAttribute("2c0a7003-92a8-4d72-9640-5004362003b5")] // 03700a2ca892724d96405004362003b5
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    sealed class DatabaseDiff: AbstractPageControl
    {
        private HtmlCode lossContentPanel;
        private HtmlCode losslessContentPanel;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SchemaDatabaseDifference databaseDifference = new SchemaDatabaseDifference(RunningContext.Actuator<IDao>(), Service<IEntityService>().Configurator);
            StringBuilder lossBuilder = new StringBuilder();
            StringBuilder losslessBuilder = new StringBuilder();
            foreach (SchemaTableDifference tableDifference in databaseDifference.Tables)
            {
                if (tableDifference.IsLoss())
                {
                    lossBuilder.AppendLine(tableDifference.GetLossComment());
                }
                string losslessComment = tableDifference.GetLosslessComment();
                if (!string.IsNullOrEmpty(losslessComment))
                {
                    losslessBuilder.AppendLine(losslessComment);
                }
            }

            lossContentPanel.SetHtmlContent(lossBuilder.ToString());
            losslessContentPanel.SetHtmlContent(losslessBuilder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle("有损差异");
            cellPanel.CreateFormContent(new HtmlPre().AddCss(BgCssName.BgWhite, SpacingCssName.P3).Append(lossContentPanel = new HtmlCode()));

            cellPanel.CreateFormTitle("无损差异");
            cellPanel.CreateFormContent(new HtmlPre().AddCss(BgCssName.BgWhite, SpacingCssName.P3).Append(losslessContentPanel = new HtmlCode()));

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton.CreatePrimary("执行架构同步")
                .AddSubmit(Submit)
                .AppendTo(bottom.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            Service<IEntityService>().Configurator.SynchronizeSchema(RunningContext, null, true);
        }
    }
}
