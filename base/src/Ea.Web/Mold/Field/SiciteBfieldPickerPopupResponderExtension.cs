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
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3fd77403-8ece-4dfc-8ba2-4ea42b029fb8")] //0374d73fce8efc4d8ba24ea42b029fb8
    public sealed class SiciteBfieldPickerPopupResponderExtension : AbstractBfieldResponderExtension<SiciteBfieldPickerPopup, AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public SiciteBfieldPickerPopupResponderExtension()
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        public SiciteBfieldPickerPopupResponderExtension(Kernel kernel, AbstractSiciteBfield bfield, Comb responderId): base(kernel, bfield, responderId)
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
            DisplayName.AddCandidate(new FormatMultilingualText(UsualTextTemplate.SingleSelect0, Bfield.TargetBentity.DisplayName));
        }
    }
}