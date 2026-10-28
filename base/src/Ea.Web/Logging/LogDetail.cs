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
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Logging;
using Ea.Web.Authorization;
using Ea.Web.Data;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("05d77403-c5b8-4687-ba04-7829ca2ce8ea")] //0374d705b8c58746ba047829ca2ce8ea
    internal sealed class LogDetail : AbstractLogDetail<LogFiltercondition, ILogInquiry>
    {
        private Control[] exceptionCells;
        private Control[] message2Cells;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SimpleTableRow tableRow = DataContext.Get<SimpleTableRow>();

            bool exceptionVisible = !String.IsNullOrEmpty(tableRow.Get<string>(LogPersistence.FIELD_EXCEPTION));
            Array.ForEach(exceptionCells, cell => cell.SetVisible(exceptionVisible));

            bool message2Visible = !String.IsNullOrEmpty(tableRow.Get<string>(LogPersistence.FIELD_MESSAGE2));
            Array.ForEach(message2Cells, cell => cell.SetVisible(message2Visible));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetString(LogField.Level));
            cellPanel.CreateFormContent(new LogLevelView());

            cellPanel.CreateFormTitle(GetString(LogField.Logger));
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_LOGGER));

            cellPanel.CreateFormTitle(GetString(UsualText.Timeconsuming));
            cellPanel.CreateFormContent(new LogTimeSpan());

            cellPanel.CreateFormTitle("线程运行标识");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_THREAD_RUN_ID));

            cellPanel.CreateFormTitle("页面模版");
            cellPanel.CreateFormContent(new LogResponderMoldView());

            cellPanel.CreateFormTitle("页面");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_RESPONDER_ID)).SetColspan(5);

            cellPanel.CreateFormTitle("元模型");
            cellPanel.CreateFormContent(new LogMetaModelView()).SetColspan(5);

            cellPanel.CreateFormTitleTop("内容");
            cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_MESSAGE)).AddCss(HtmlPreCssName.Wrapable)).SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);

            exceptionCells = new Control[2];
            exceptionCells[0] = cellPanel.CreateFormTitleTop("异常");
            exceptionCells[1] = cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_EXCEPTION)).AddCss(HtmlPreCssName.Wrapable)).SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);

            message2Cells = new Control[2];
            message2Cells[0] = cellPanel.CreateFormTitleTop("补充内容");
            message2Cells[1] = cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, LogPersistence.FIELD_MESSAGE2)).AddCss(HtmlPreCssName.Wrapable)).SetColspan(5 ).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);
        }
    }
}