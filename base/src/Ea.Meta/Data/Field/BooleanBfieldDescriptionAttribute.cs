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

using Ea.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 布尔字段描述特征基类
    /// </summary>
    public sealed class BooleanBfieldDescriptionAttribute : FieldBfieldDescriptionAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public BooleanBfieldDescriptionAttribute()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public BooleanMeaning UsualMeaning
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ColorType TrueColor
        {
            get;
            set;
        } = ColorType.Success;

        /// <summary>
        /// 
        /// </summary>
        public ColorType FalseColor
        {
            get;
            set;
        } = ColorType.Secondary;
    }
}
