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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(QueryOperation))]
    [EntityResponderExtension(HasId = NullableBoolean.True)]
    [XmlSerializable]
    [GuidAttribute("c0f91abd-eb36-4831-8789-969c7765ff1e")] //bd1af9c036eb31488789969c7765ff1e
    public sealed class SiciteMultiplePickerPopupResponderExtension : BentityOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public SiciteMultiplePickerPopupResponderExtension()
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public SiciteMultiplePickerPopupResponderExtension(IRunningContext runningContext, Bentity bentity, BentityOperation operation, Comb responderId)
            : base(runningContext.Kernel, typeof(SiciteMultiplePickerPopup), bentity.Entity, operation, responderId)
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(new FormatMultilingualText(UsualTextTemplate.MultipleSelect0, Bentity.DisplayName));
        }
    }
}
