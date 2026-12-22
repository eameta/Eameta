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

using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Data.Operational;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("a0d77403-355e-49fb-a9bb-1821a95c823b")] //0374d7a05e35fb49a9bb1821a95c823b
    public sealed class SiciteBfieldPickerPopupMdiHeadDynamicPresence : AbstractDynamicPresence<MdiHead>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MdiHead current)
        {
            current.AddCss(MdiHeadCssName.Default);
            PickerPopupFunctionButton.EnsureOnHead(runningContext, current, PickerPopupFunction.Close);

            // 设计器里已手动放置新增入口时，不重复添加
            foreach (Control child in current.Right)
            {
                if (child is AddOperationHyperlink)
                {
                    return;
                }
            }

            // 页头右侧的“新增待选择表数据”入口（设计态进入布局，保存后自动选中）
            SiciteBfieldPickerPopupResponderExtension responderExtension = current.Responder.GetExtension<SiciteBfieldPickerPopupResponderExtension>(runningContext);
            Bentity bentity = responderExtension.Bfield.TargetBentity;
            AddOperation addOperation = BentityOperation.NullSafeGetDefault<AddOperation>(runningContext, bentity.EntityName);
            if (addOperation != null && AddResponderExtension.TryGetDefault(runningContext, addOperation.Id, out AddResponderExtension addResponderExtension))
            {
                new AddOperationHyperlink()
                    .AppendTo<AddOperationHyperlink>(current.Right)
                    .SetOperation(addOperation.Id)
                    .SetResponderKey(addResponderExtension.Responder.Key)
                    .SetUsualTarget(AnchorTarget.Modal)
                    .SetModalSize(ModalSize.Full)
                    .SetContent(new EnumText(UsualText.Add))
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
            }
        }
    }
}
