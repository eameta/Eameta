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
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractNumericBfieldInput<TData, TField> : AbstractBfieldInput<TData, TField>
        where TField: AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public AbstractNumericBfieldInput() : base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            ZeroInputVisibleOptions zeroInputVisible;
            if (TryGetOptions<ZeroInputVisibleOptions>(out zeroInputVisible) && zeroInputVisible.Value)
            {
                AddAttribute("ea-zero-input-visible", zeroInputVisible.Value.ToString());
            }
            else
            {
                // 输入为空时的值
                AddAttribute("empty-value", "0");
            }
        }
    }
}
