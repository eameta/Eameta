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
using System.Text;

namespace Ea.Web.UI.Designable
{
    /// <summary>
    /// 控件插入选项
    /// </summary>
    public class ControlInsertionOptions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="targetProperty"></param>
        public ControlInsertionOptions(Control target, string targetProperty)
        {
            Target = target;
            TargetProperty = targetProperty;
        }

        /// <summary>
        /// 要插入的目标控件
        /// </summary>
        public Control Target
        {
            get;
        }

        /// <summary>
        /// 要插入的目标控件容器属性名称
        /// </summary>
        public string TargetProperty
        {
            get;
        }
    }
}
