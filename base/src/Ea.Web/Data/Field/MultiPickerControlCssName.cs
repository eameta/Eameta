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
using Ea.Web.Css;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 多选控件显示样式
    /// </summary>
    [EnumCssTarget(typeof(MultiBiciteBfieldInput))]
    [EnumCssGroup]
    [Guid("4bf29303-d71d-42da-b656-d5000bedd723")] //0393f24b1dd7da42b656d5000bedd723
    public enum MultiPickerControlCssName
    {
        /// <summary>
        /// 编辑
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0393f24d83bc7d42b4a210d9bacc55c1", FixedName = "ea-multipicker-edit")] //4df29303-bc83-427d-b4a2-10d9bacc55c1
        Edit,
        /// <summary>
        /// 查看
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0393f24e7c460546afce5ac1f1052c51", FixedName = "ea-multipicker-view")] //4ef29303-467c-4605-afce-5ac1f1052c51
        View
    }
}
