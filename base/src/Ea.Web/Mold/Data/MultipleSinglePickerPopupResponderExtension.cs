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
using Ea.Authorization;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("53c47803-c9d7-4a29-a06b-2f186628b6a6")] //0378c453d7c9294aa06b2f186628b6a6
    public sealed class MultipleSinglePickerPopupResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public MultipleSinglePickerPopupResponderExtension()
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool CheckModuleImpl(IRunningContext runningContext, Principal principal, bool silence)
        {
            // 跳过模块权限
            return true;
        }
    }
}
