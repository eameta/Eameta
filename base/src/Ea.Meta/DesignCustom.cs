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

using Ea.Customization;
using Ea.Net;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 设计客制化
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("892c9603-41a5-411c-997b-ac39d86f6faa")] //03962c89a5411c41997bac39d86f6faa
    public sealed class DesignCustom: Custom
    {
        /// <summary>
        /// 默认表单项跨度
        /// </summary>
        public const Grid12Colspan SHEET_ITEM_COLSPAN_DEFAULT = Grid12Colspan.Half;

        #region 默认值

        /// <summary>
        /// 表单项跨度
        /// </summary>
        [XmlIgnoreValue(SHEET_ITEM_COLSPAN_DEFAULT)]
        public Grid12Colspan SheetItemColspan
        {
            get;
            set;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static DesignCustom Get(IRunningContext runningContext)
        {
            DesignCustom designCustom;
            if (CustomUtil.TryGet(runningContext, out designCustom))
            {
                return designCustom;
            }
            else
            {
                return new DesignCustom();
            }
        }
    }
}
