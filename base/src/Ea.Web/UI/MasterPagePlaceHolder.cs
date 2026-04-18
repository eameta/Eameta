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
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 母版页占位控件
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("b7d77403-bd41-46ac-a793-accc0523ad75")] //0374d7b741bdac46a793accc0523ad75
    public sealed class MasterPagePlaceHolder: AbstractHtmlContainerElementControl, INamingContainer
    {
        /// <summary>
        /// 母版页占位控件
        /// </summary>
        public MasterPagePlaceHolder(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public static MasterPagePlaceHolder Find(Control root)
        {
            MasterPagePlaceHolder target = null;
            root.Recursive(control =>
            {
                if (control is MasterPagePlaceHolder placeHolder)
                {
                    target = placeHolder;
                    return false;
                }
                return true;
            });
            return target;
        }
    }
}
