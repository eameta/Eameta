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
using Ea.Data.Operational;
using Ea.Web.Data.Operational;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data
{
    /// <summary>
    /// 表单编辑按钮区（支持新增和修改）
    /// </summary>
    [GuidAttribute("7be06f03-8448-4f9d-b77b-7564b67a7ff5")] //036fe07b48849d4fb77b7564b67a7ff5
    public sealed class ButtonsBarEdataDynamicPresence : AbstractDynamicPresence<ButtonsBar>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, ButtonsBar root)
        {
            root.AddCss(ButtonsBarCssName.Base, ButtonsBarCssName.Bottom);

            DataItemResource dataItemResource;
            if (parent.DataResource.Items.TryGet<Edata>(String.Empty, out dataItemResource))
            {
                AddOperation addOperation;
                if (dataItemResource.TryGetSpec<AddOperation>(out addOperation))
                {
                    AddOperationButton saveButton = Control.Create<AddOperationButton>()
                        .SetOperationId(addOperation.Id)
                        .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                        .AppendTo<AddOperationButton>(root.Right);
                    saveButton.Content = runningContext.Kernel.Resource.GetString(UsualText.Save);
                }

                ModifyOperation modifyOperation;
                if (dataItemResource.TryGetSpec<ModifyOperation>(out modifyOperation))
                {
                    ModifyOperationButton saveButton = Control.Create<ModifyOperationButton>()
                        .SetOperationId(modifyOperation.Id)
                        .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                        .AppendTo<ModifyOperationButton>(root.Right);
                    saveButton.Content = runningContext.Kernel.Resource.GetString(UsualText.Save);
                }
            }
        }
    }
}
