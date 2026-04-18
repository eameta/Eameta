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
