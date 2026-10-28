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

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("49d77403-1ca7-4397-9181-003261e0f1b1")] //0374d749a71c97439181003261e0f1b1
    public sealed class DesigningControlInformation
    {
        private readonly Control control;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        public DesigningControlInformation(Control control)
        {
            this.control = control;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DesignId
        {
            get { return control.DesignId; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Control
        {
            get { return control; }
        }
    }
}
