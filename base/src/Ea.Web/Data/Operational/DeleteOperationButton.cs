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
using Ea.Acting;
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Filling;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Delete))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Button)]
    [GuidAttribute("90056d03-1e0c-48cb-8109-760cd675f8bf")] //036d05900c1ecb488109760cd675f8bf
    public sealed class DeleteOperationButton : BentityOperationButton<DeleteOperation>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        /// <param name="actSequence"></param>
        protected override void OnActSequenceExecuting(string eventArgument, ActSequence actSequence)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            actSequence.Add(new DeleteOperationAct(Operation, data.Id), ActSequenceStage.Main);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Remove(BtnCssName.BtnPrimary, BtnCssName.BtnOutlinePrimary);
            CssName.Add(BtnCssName.BtnDanger);
            SetContent(new EnumText(UsualText.Delete));
        }
    }
}