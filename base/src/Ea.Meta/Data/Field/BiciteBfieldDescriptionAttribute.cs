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
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 引用多表字段描述特征基类
    /// </summary>
    public class BiciteBfieldDescriptionAttribute : BfieldDescriptionAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityTag"></param>
        public BiciteBfieldDescriptionAttribute(string entityTag)
        {
            EntityTag = entityTag;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityTag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteDeletingMode DeletingMode
        {
            get;
            set;
        } = CiteDeletingMode.Auto;

        /// <summary>
        /// 跳过引用检查
        /// </summary>
        public bool SkipCitingCheck
        {
            get;
            set;
        }
    }
}
