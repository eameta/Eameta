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
    [GuidAttribute("c5b58773-ef4c-4ced-966d-983a4706d1b8")] //7387b5c54cefed4c966d983a4706d1b8
    public sealed class SiciteMultiplePickerPopupResponderExtension : WebFormResponderExtension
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
