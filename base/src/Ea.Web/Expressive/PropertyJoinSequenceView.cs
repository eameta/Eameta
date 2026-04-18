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

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyJoinSequenceView<T>: AbstractPropertyControl<T, JoinSequence>, INamingContainer
    {
        readonly JoinSequenceView view;

        /// <summary>
        /// 
        /// </summary>
        public PropertyJoinSequenceView()
        {
            view = new JoinSequenceView();
            Controls.Append(view);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool EndEntityIsShow
        {
            get => view.EndEntityIsShow;
            set => view.EndEntityIsShow = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="value"></param>
        protected override void PreRender(T target, JoinSequence value)
        {
            base.PreRender(target, value);
            view.Value = value;
        }
    }
}
